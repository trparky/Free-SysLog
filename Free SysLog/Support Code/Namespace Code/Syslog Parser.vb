Imports System.Collections.Concurrent
Imports System.ComponentModel
Imports System.Net
Imports System.Text.RegularExpressions
Imports System.Threading
Imports System.Threading.Tasks
Imports Free_SysLog.SupportCode

Namespace SyslogParser
    Public Module SyslogParser
        Private ReadOnly rfc5424Regex As New Regex("<(?<priority>[0-9]+)>(?:\d ){0,1}(?<timestamp>[0-9]{4}[-.](?:1[0-2]|0[1-9])[-.](?:3[01]|[12][0-9]|0[1-9])T(?:2[0-3]|[01][0-9]):[0-5][0-9]:[0-5][0-9](?:\.[0-9]+)?Z)(?: -){0,1} (?<hostname>(?:\\.|[^\n\r ])+) (?:\d+ ){0,1}(?<appname>(?:\\.|[^\n\r:]+?)(?: \d*){0,1}):{0,1} (?:- - %% ){0,1}(?<message>.+?)(?=\s*<\d+>|$)", RegexOptions.Compiled) ' PERFECT!
        Private ReadOnly rfc5424TransformRegex As New Regex("<{0,1}(?<priority>[0-9]{0,})>{0,1}(?<timestamp>(?:Jan|Feb|Mar|Apr|May|Jun|Jul|Aug|Sep|Oct|Nov|Dec) {1,2}[0-9]{1,2} [0-2][0-9]:[0-5][0-9]:[0-5][0-9]) (?<hostname>(?:\\.|[^\n\r ])+)(?: \:){0,1} \[{0,1}(?<appname>(?:\\.|[^\n\r:]+))\]{0,1}:{0,1} {0,1}(?<message>.+?)(?=\s*<\d+>|$)", RegexOptions.Compiled) ' PERFECT!

        Private ReadOnly embeddedCommandParsingRegEx As New Regex("([A-Z_][A-Z0-9_]*)\(([^()]*)\)", RegexOptions.Compiled)
        Private ReadOnly embeddedCommandParsingCheck As New Regex("\b(IF|UPPER(?:CASE)?|LOWER(?:CASE)?|TRIM|NSLOOKUP)\s*\(", RegexOptions.Compiled Or RegexOptions.IgnoreCase)

        Private ReadOnly TimeStampOffsetRegexMatch As New Regex("[+-]\d{2}:\d{2}$", RegexOptions.Compiled)

        Private ReadOnly NumberRemovingRegex As New Regex("([A-Za-z-]*)\[[0-9]*\]", RegexOptions.Compiled)
        Private ReadOnly SyslogPreProcessor1 As New Regex("\d+ (<\d+>)", RegexOptions.Compiled)
        Private ReadOnly SyslogPreProcessor2 As New Regex("(<\d+>)", RegexOptions.Compiled)

        Private Const strNewLine As String = "{newline}"

        Public Function MakeLocalDataGridRowEntry(strLogText As String, ByRef dataGrid As DataGridView, Optional strLogType As String = "Informational, Local") As MyDataGridViewRow
            Dim MyDataGridViewRow As MyDataGridViewRow = MakeDataGridRow(serverTimeStamp:=Now,
                                   dateObject:=Now,
                                   strTime:=Now.ToString,
                                   strSourceAddress:=IPAddress.Loopback.ToString,
                                   strHostname:="Local",
                                   strRemoteProcess:=Nothing,
                                   strLog:=strLogText,
                                   strLogType:=strLogType,
                                   boolAlerted:=False,
                                   strRawLogText:=Nothing,
                                   strAlertText:=Nothing,
                                   AlertType:=AlertType.None,
                                   dataGrid:=dataGrid)

            Return MyDataGridViewRow
        End Function

        Public Function MakeDataGridRow(serverTimeStamp As Date, dateObject As Date, strTime As String, strSourceAddress As String, strHostname As String, strRemoteProcess As String, strLog As String, strLogType As String, boolAlerted As Boolean, strRawLogText As String, strAlertText As String, AlertType As AlertType, ByRef dataGrid As DataGridView) As MyDataGridViewRow
            Dim MyDataGridViewRow As New MyDataGridViewRow

            With MyDataGridViewRow
                .CreateCells(dataGrid)
                .Cells(ColumnIndex_ComputedTime).Value = Date.Parse(strTime)
                .Cells(ColumnIndex_LogType).Value = If(String.IsNullOrWhiteSpace(strLogType), "", strLogType)
                .Cells(ColumnIndex_IPAddress).Value = strSourceAddress
                .Cells(ColumnIndex_RemoteProcess).Value = If(String.IsNullOrWhiteSpace(strRemoteProcess), "", strRemoteProcess)
                .Cells(ColumnIndex_Hostname).Value = If(String.IsNullOrWhiteSpace(strHostname), "", strHostname)
                .Cells(ColumnIndex_ServerTime).Value = ToIso8601Format(serverTimeStamp)
                .Cells(ColumnIndex_LogText).Value = strLog.Trim()
                .Cells(ColumnIndex_Alerted).Value = If(boolAlerted, "Yes", "No")
                .DateObject = dateObject
                .BoolAlerted = boolAlerted
                .ServerDate = serverTimeStamp
                .RawLogData = strRawLogText
                .AlertText = strAlertText
                .alertType = AlertType
                .GUID = Guid.NewGuid()

                If My.Settings.font IsNot Nothing Then
                    .DefaultCellStyle = DataGridViewCellStyle
                    .Cells(ColumnIndex_Alerted).Style = DataGridViewCellStyle_AlertedCell
                    .Cells(ColumnIndex_ComputedTime).Style = DataGridViewCellStyle_ComputedCell
                End If
            End With

            Return MyDataGridViewRow
        End Function

        Public Sub AddToLogList(strTimeStampFromServer As String, strLogText As String)
            If strLogText.CaseInsensitiveContains(strNewLine) Then strLogText = strLogText.Replace(strNewLine, vbCrLf).Trim

            Dim currentDate As Date = Now.ToLocalTime
            Dim serverDate As Date

            If String.IsNullOrWhiteSpace(strTimeStampFromServer) Then
                serverDate = currentDate
            Else
                Try
                    serverDate = ParseTimestamp(strTimeStampFromServer)
                Catch ex As FormatException
                    serverDate = currentDate
                    AddToLogList(Nothing, $"Unable to parse timestamp {strQuote}{strTimeStampFromServer.Trim}{strQuote}.")
                End Try
            End If

            ParentForm.Invoke(Sub()
                                  ParentForm.Logs.Rows.Add(MakeLocalDataGridRowEntry(strLogText, ParentForm.Logs))
                                  ParentForm.UpdateLogCount()
                                  ParentForm.SelectLatestLogEntry()
                                  ParentForm.BtnSaveLogsToDisk.Enabled = True
                                  If ParentForm.intSortColumnIndex = 0 And ParentForm.sortOrder = SortOrder.Descending Then InitializeMyDataGridViewRowComparer.InitializeMyDataGridViewRowComparer(ParentForm.Logs, ParentForm.intSortColumnIndex, ListSortDirection.Descending)

                                  ParentForm.NotifyIcon.Text = $"Free SysLog{vbCrLf}Last log received at {currentDate}."
                                  ParentForm.UpdateLogCount()
                                  ParentForm.BtnSaveLogsToDisk.Enabled = True

                                  If ParentForm.ChkEnableAutoScroll.Checked And ParentForm.Logs.Rows.Count > 0 And ParentForm.intSortColumnIndex = 0 Then
                                      boolIsProgrammaticScroll = True
                                      ParentForm.Logs.BeginInvoke(Sub()
                                                                      ParentForm.Logs.FirstDisplayedScrollingRowIndex = If(ParentForm.sortOrder = SortOrder.Ascending, ParentForm.Logs.Rows.Count - 1, 0)
                                                                  End Sub)
                                  End If
                              End Sub)
        End Sub

        ''' <summary>
        ''' Parses the priority value from the syslog message and returns the corresponding facility and severity as per RFC 5424.
        ''' </summary>
        ''' <param name="strPriority">The String representation of the PRI.</param>
        ''' <returns>A Tuple representing what the PRI string means.</returns>
        ''' <exception cref="FormatException" />
        Private Function GetSeverityAndFacility(strPriority As String) As (Facility As String, Severity As String)
            If String.IsNullOrWhiteSpace(strPriority) Then
                Throw New FormatException("Empty PRI input")
            End If

            strPriority = strPriority.Replace("<", "").Replace(">", "").Trim

            Dim priorityNumber As Integer

            If Not Integer.TryParse(strPriority, priorityNumber) Then
                Throw New FormatException($"Invalid PRI: not a valid 32-bit integer: {strPriority}")
            End If

            If priorityNumber < 0 OrElse priorityNumber > 191 Then
                Throw New FormatException($"Invalid PRI: out of range (0–191): {priorityNumber}")
            End If

            Dim severityLevels() As String = {"Emergency", "Alert", "Critical", "Error", "Warning", "Notice", "Informational", "Debug"}

            ' Define the facility levels as per RFC 5424
            Dim facilityLevels() As String = {"Kernel messages", "User-level messages", "Mail system", "System daemons",
                                               "Security/authorization messages", "Messages generated internally by syslogd",
                                               "Line printer subsystem", "Network news subsystem", "UUCP subsystem",
                                               "Clock daemon", "Security/authorization messages", "FTP daemon",
                                               "NTP subsystem", "Log audit", "Log alert", "Clock daemon",
                                               "Local use 0", "Local use 1", "Local use 2", "Local use 3", "Local use 4",
                                               "Local use 5", "Local use 6", "Local use 7"}

            ' Calculate facility and severity
            Dim facility As Integer = priorityNumber \ 8
            Dim severity As Integer = priorityNumber Mod 8

            ' Return facility and severity descriptions
            Return (facilityLevels(facility), severityLevels(severity))
        End Function

        ''' <summary>Parses a date timestamp in String format to a Date Object.</summary>
        ''' <param name="timestamp">A date timestamp in String format.</param>
        ''' <returns>A Date Object.</returns>
        ''' <exception cref="ArgumentException">Throws if timestamp is null or empty.</exception>
        ''' <exception cref="FormatException">Throws if the function can't parse the input.</exception>
        ''' <remarks>
        ''' Supported formats:
        ''' - ISO 8601/RFC 3339 UTC: "yyyy-MM-ddTHH:mm:ssZ" or "yyyy-MM-ddTHH:mm:ss.fffZ"
        ''' - ISO 8601/RFC 3339 with timezone: "yyyy-MM-ddTHH:mm:ss.fffzzz" or "yyyy-MM-ddTHH:mm:sszzz"
        ''' - Syslog style: "MMM dd HH:mm:ss" (current year assumed)
        ''' - Slash format: "M/d/yyyy h:mm:ss" or "d/M/yyyy H:mm:ss" (localized based on culture)
        ''' </remarks>
        Public Function ParseTimestamp(timestamp As String) As Date
            ' Input validation
            If String.IsNullOrWhiteSpace(timestamp) Then
                Throw New ArgumentException("Timestamp cannot be null or empty.", NameOf(timestamp))
            End If

            Dim parsedDate As Date
            Dim userCulture As Globalization.CultureInfo = Globalization.CultureInfo.CurrentCulture
            Dim isEuropeanDateFormat As Boolean = userCulture.DateTimeFormat.ShortDatePattern.StartsWith("d"c)

            Try
                If timestamp.EndsWith("Z"c) Then
                    ' RFC 3339/ISO 8601 format with UTC timezone and optional milliseconds
                    parsedDate = ParseUtcTimestamp(timestamp)
                ElseIf HasTimezoneOffset(timestamp) Then
                    ' RFC 3339/ISO 8601 format with timezone offset and optional milliseconds
                    parsedDate = ParseTimestampWithOffset(timestamp)
                ElseIf timestamp.Length >= 15 AndAlso Char.IsLetter(timestamp(0)) Then
                    ' "MMM dd HH:mm:ss" format (like "Sep  4 22:39:12")
                    parsedDate = ParseSyslogTimestamp(timestamp)
                ElseIf timestamp.Contains("/"c) Then
                    ' Slash-delimited format with optional AM/PM
                    parsedDate = ParseSlashTimestamp(timestamp, isEuropeanDateFormat)
                Else
                    Throw New FormatException($"Unknown timestamp format: '{timestamp}'")
                End If
            Catch ex As FormatException
                Throw New FormatException($"Unable to parse timestamp '{timestamp}': {ex.Message}", ex)
            Catch ex As ArgumentException
                Throw
            End Try

            Return parsedDate
        End Function

        ''' <summary>Checks if timestamp contains a timezone offset indicator.</summary>
        Private Function HasTimezoneOffset(timestamp As String) As Boolean
            ' Look for timezone offset pattern like +05:30 or -08:00 at the end
            Return TimeStampOffsetRegexMatch.IsMatch(timestamp)
        End Function

        ''' <summary>Parses UTC timestamp ending with 'Z'.</summary>
        Private Function ParseUtcTimestamp(timestamp As String) As Date
            Dim workingTimestamp As String = timestamp

            ' Handle timestamp with extra colon before milliseconds (e.g., "yyyy-MM-ddTHH:mm:ss:fffZ")
            If workingTimestamp.Contains(":"c) AndAlso workingTimestamp.Count(Function(c) c = ":"c) = 3 Then
                workingTimestamp = workingTimestamp.Remove(workingTimestamp.LastIndexOf(":"c), 1).Insert(workingTimestamp.LastIndexOf(":"c), ".")
            End If

            Dim format As String = If(workingTimestamp.Contains("."c), "yyyy-MM-ddTHH:mm:ss.fffZ", "yyyy-MM-ddTHH:mm:ssZ")
            Return Date.ParseExact(workingTimestamp, format, Globalization.CultureInfo.InvariantCulture, Globalization.DateTimeStyles.AdjustToUniversal)
        End Function

        ''' <summary>Parses timestamp with timezone offset.</summary>
        Private Function ParseTimestampWithOffset(timestamp As String) As Date
            Dim format As String = If(timestamp.Contains("."c), "yyyy-MM-ddTHH:mm:ss.fffzzz", "yyyy-MM-ddTHH:mm:sszzz")
            Dim parsedDateOffset As DateTimeOffset = DateTimeOffset.ParseExact(timestamp, format, Globalization.CultureInfo.InvariantCulture)
            Return parsedDateOffset.DateTime
        End Function

        ''' <summary>Parses syslog-style timestamp (MMM dd HH:mm:ss).</summary>
        Private Function ParseSyslogTimestamp(timestamp As String) As Date
            ' Handle single-digit day (e.g., "Sep  4" becomes "Sep 04")
            Dim normalizedTimestamp As String = timestamp.Replace("  ", " 0")
            Dim parsedDate As Date = Date.ParseExact(normalizedTimestamp, "MMM dd HH:mm:ss", Globalization.CultureInfo.InvariantCulture)

            ' Add current year - handle year boundary cases
            Dim currentDate As Date = Date.Now
            parsedDate = parsedDate.AddYears(currentDate.Year - parsedDate.Year)

            ' If the parsed date is more than 30 days in the future, assume it's from last year
            ' (This handles the Dec 31 -> Jan 1 boundary case)
            If parsedDate.Subtract(currentDate).TotalDays > 30 Then
                parsedDate = parsedDate.AddYears(-1)
            End If

            Return parsedDate
        End Function

        ''' <summary>Parses slash-delimited timestamp with culture awareness.</summary>
        Private Function ParseSlashTimestamp(timestamp As String, isEuropeanDateFormat As Boolean) As Date
            Dim hasAmPm As Boolean = timestamp.EndsWith("PM", StringComparison.OrdinalIgnoreCase) OrElse timestamp.EndsWith("AM", StringComparison.OrdinalIgnoreCase)

            Dim format As String
            If isEuropeanDateFormat Then
                format = If(hasAmPm, "d/M/yyyy H:mm:ss tt", "d/M/yyyy H:mm:ss")
            Else
                format = If(hasAmPm, "M/d/yyyy h:mm:ss tt", "M/d/yyyy h:mm:ss")
            End If

            Return Date.ParseExact(timestamp, format, Globalization.CultureInfo.InvariantCulture)
        End Function

        Public Function ConvertLineFeeds(strInput As String) As String
            strInput = strInput.Replace(vbCrLf, vbLf) ' Temporarily replace all CRLF with LF
            strInput = strInput.Replace(vbCr, vbLf)   ' Convert standalone CR to LF
            strInput = strInput.Replace(vbLf, vbCrLf) ' Finally, replace all LF with CRLF
            Return strInput.Trim()
        End Function

        Private Function IsRegexMatch(regex As Regex, strRawLogText As String, ByRef match As Match) As Boolean
            match = regex.Match(strRawLogText)
            Return match.Success
        End Function

        Private Function TrySplitLogEntries(regex As Regex, input As String, ByRef matches As String()) As Boolean
            If IsRegexMatch(regex, input, Nothing) Then
                matches = regex.Split(input)
                Return True
            End If

            Return False
        End Function

        Public Sub ProcessIncomingLog(strRawLogText As String, strSourceIP As String)
            Try
                If Not String.IsNullOrWhiteSpace(strRawLogText) AndAlso Not String.IsNullOrWhiteSpace(strSourceIP) Then
                    ' Convert all linefeeds.
                    strRawLogText = ConvertLineFeeds(strRawLogText)

                    ' Do some pre-processing so that we can separate out the data more easily.
                    strRawLogText = strRawLogText.Replace(vbCrLf, strNewLine).Replace(vbLf, strNewLine)
                    strRawLogText = SyslogPreProcessor1.Replace(strRawLogText, "$1")
                    strRawLogText = SyslogPreProcessor2.Replace(strRawLogText, vbCrLf & "$1")

                    ' Split off each syslog entry by using vbCrLf as a delimiter.
                    Dim matches As String() = strRawLogText.Split(vbCrLf)

                    ' Check to see if we have anything to work with before we go into the loop.
                    If matches.Length <> 0 Then
                        ' Now work with each syslog entry.
                        For Each strMatch As String In matches
                            If Not String.IsNullOrWhiteSpace(strMatch) Then
                                ProcessIncomingLog_SubRoutine(strMatch, strSourceIP)
                            End If
                        Next
                    Else
                        ' Nope, log it as unable to be parsed.
                        AddToLogList(Nothing, $"Unable to parse log {strQuote}{strRawLogText}{strQuote}.")
                    End If
                End If
            Catch ex As Exception
                AddToLogList(Nothing, $"{ex.Message} -- {RemovePathFromExceptionString(ex.StackTrace)}{vbCrLf}Data from Server: {strRawLogText}")
            End Try
        End Sub

        Public Sub ProcessIncomingLog_SubRoutine(strRawLogText As String, strSourceIP As String)
            Try
                If Not String.IsNullOrWhiteSpace(strRawLogText) AndAlso Not String.IsNullOrWhiteSpace(strSourceIP) Then
                    Dim boolIgnored As Boolean = False
                    Dim boolAlerted As Boolean = False
                    Dim strTuplePriority As (Facility As String, Severity As String) = (Nothing, Nothing)
                    Dim strPriority As String = Nothing
                    Dim strMessage As String = Nothing
                    Dim strTimeStamp As String = Nothing
                    Dim strHostname As String = Nothing
                    Dim strCustomHostname As String = Nothing
                    Dim strAppName As String = Nothing
                    Dim strAlertText As String = Nothing
                    Dim AlertType As AlertType = AlertType.None
                    Dim strIgnoredPattern As String = Nothing
                    Dim boolRecordIgnoredLog As Boolean = False
                    Dim strPriorityString As String = Nothing

                    If My.Settings.ProcessReplacementsInSyslogDataFirst AndAlso replacementsList IsNot Nothing AndAlso replacementsList.Any() Then
                        strRawLogText = ProcessReplacements(strRawLogText)
                    End If

                    ' Step 1: Use Regex to extract the RFC 5424 header and the message
                    Dim match As Match = Nothing

                    If IsRegexMatch(rfc5424TransformRegex, strRawLogText, match) OrElse IsRegexMatch(rfc5424Regex, strRawLogText, match) Then
                        ' Handling the transformation to RFC 5424 format
                        strPriority = If(String.IsNullOrWhiteSpace(match.Groups("priority").Value), "", match.Groups("priority").Value)
                        strTimeStamp = If(String.IsNullOrWhiteSpace(match.Groups("timestamp").Value), "", match.Groups("timestamp").Value)
                        strHostname = If(String.IsNullOrWhiteSpace(match.Groups("hostname").Value), "", match.Groups("hostname").Value)
                        strAppName = If(String.IsNullOrWhiteSpace(match.Groups("appname").Value), "", match.Groups("appname").Value)
                        strMessage = If(String.IsNullOrWhiteSpace(match.Groups("message").Value), "", match.Groups("message").Value)

                        If SupportCode.hostnames.TryGetValue(strSourceIP, strCustomHostname) Then strHostname = strCustomHostname

                        If Not String.IsNullOrWhiteSpace(strPriority) Then strTuplePriority = GetSeverityAndFacility(strPriority)
                    Else
                        strTimeStamp = Now.ToString
                        strHostname = ""
                        strAppName = ""
                        strTuplePriority = ("Local", "Error")
                        strMessage = $"The log entry did not match a supported syslog format. Below is the raw entry:{vbCrLf}{strRawLogText}" ' Something went wrong, we couldn't parse the entry so we're going to just pass the raw log entry to the program.
                    End If

                    If Not String.IsNullOrWhiteSpace(strMessage) AndAlso strMessage.CaseInsensitiveContains(strNewLine) Then strMessage = strMessage.Replace(strNewLine, vbCrLf).Trim

                    If My.Settings.RemoveNumbersFromRemoteApp Then strAppName = NumberRemovingRegex.Replace(strAppName, "$1")

                    ' Step 3: Handle the ignored logs and alerts
                    If Not My.Settings.ProcessReplacementsInSyslogDataFirst Then
                        If ignoredList IsNot Nothing AndAlso ignoredList.Any() Then
                            boolIgnored = ProcessIgnoredLogPreferences(strRawLogText, strAppName, strIgnoredPattern, boolRecordIgnoredLog)
                        End If

                        If replacementsList IsNot Nothing AndAlso replacementsList.Any() Then strMessage = ProcessReplacements(strMessage)
                    Else
                        If ignoredList IsNot Nothing AndAlso ignoredList.Any() Then
                            boolIgnored = ProcessIgnoredLogPreferences(strRawLogText, strAppName, strIgnoredPattern, boolRecordIgnoredLog)
                        End If
                    End If

                    If Not String.IsNullOrWhiteSpace(strPriority) Then strPriorityString = $"{strTuplePriority.Severity}, {strTuplePriority.Facility}"

                    If Not boolIgnored Then
                        Dim strLimitBy As String = Nothing

                        ParentForm.boxLimitBy.Invoke(Sub() strLimitBy = ParentForm.boxLimitBy.Text)

                        With recentUniqueObjects
                            If Not String.IsNullOrWhiteSpace(strPriorityString) AndAlso .logTypes.Add(strPriorityString) AndAlso strLimitBy.Equals("Log Type", StringComparison.OrdinalIgnoreCase) Then
                                ParentForm.boxLimiter.Items.Add(strPriorityString)
                            End If

                            If .processes.Add(strAppName) AndAlso strLimitBy.Equals("Remote Process", StringComparison.OrdinalIgnoreCase) Then
                                ParentForm.boxLimiter.Items.Add(strAppName)
                            End If

                            If .hostNames.Add(strHostname) AndAlso strLimitBy.Equals("Source Hostname", StringComparison.OrdinalIgnoreCase) Then
                                ParentForm.boxLimiter.Items.Add(strHostname)
                            End If

                            If .ipAddresses.Add(strSourceIP) AndAlso strLimitBy.Equals("Source IP Address", StringComparison.OrdinalIgnoreCase) Then
                                ParentForm.boxLimiter.Items.Add(strSourceIP)
                            End If
                        End With
                    End If

                    Dim rowGUID As Guid = Guid.NewGuid

                    If alertsList IsNot Nothing AndAlso alertsList.Any() Then boolAlerted = ProcessAlerts(strMessage, strAlertText, Now.ToString, strSourceIP, strRawLogText, AlertType, rowGUID)

                    ' Step 4: Add to log list, separating header and message
                    If Not My.Settings.OnlySaveAlertedLogs OrElse boolAlerted Then
                        AddToLogList(strTimeStamp, strSourceIP, strHostname, strAppName, strMessage, boolIgnored, boolAlerted, strPriorityString, strRawLogText, strAlertText, AlertType, strIgnoredPattern, boolRecordIgnoredLog, rowGUID)
                    End If
                End If
            Catch ex2 As FormatException
                AddToLogList(Nothing, $"{ex2.Message}{vbCrLf}The log that failed parsing was...{vbCrLf}{strRawLogText}")
            Catch ex As Exception
                AddToLogList(Nothing, $"{ex.Message} -- {RemovePathFromExceptionString(ex.StackTrace)}{vbCrLf}Data from Server: {strRawLogText}")
            End Try
        End Sub

        Private Function MatchPattern(strInput As String, strPattern As String, boolUseRegex As Boolean, boolCaseSensitive As Boolean) As Boolean
            If boolUseRegex Then
                Return GetCachedRegex(IgnoredRegexCache, strPattern, boolCaseSensitive).IsMatch(strInput)
            Else
                If boolCaseSensitive Then
                    Return strInput.Contains(strPattern)
                Else
                    Return strInput.CaseInsensitiveContains(strPattern)
                End If
            End If
        End Function

        Private Function ProcessIgnoredLogPreferences(message As String, remoteProcess As String, ByRef strIgnoredPattern As String, ByRef boolRecordIgnoredLog As Boolean) As Boolean
            Dim strFailedPattern As String = Nothing
            Dim matchFound As Boolean = False
            Dim _strIgnoredPattern As String = Nothing
            Dim boolInternalRecordLog As Boolean = False

            Try
                ' Use a thread-safe flag to stop Parallel.ForEach as soon as a match is found.
                ' This ensures that only the first match updates the result.
                Dim lockObj As New Object()

                ' Parallel loop to check each pattern concurrently
                Parallel.ForEach(ignoredList.GetSnapshot, parallelForEachLoopOptions, Sub(ignoredClassInstance As IgnoredClass, state As ParallelLoopState)
                                                                                          If Not matchFound Then ' Check this flag to prevent unnecessary checks after a match
                                                                                              Dim strRegexPattern As String = ignoredClassInstance.StrIgnore
                                                                                              strFailedPattern = strRegexPattern

                                                                                              Dim boolDidWeMatch As Boolean = False
                                                                                              Dim strInput As String

                                                                                              If ignoredClassInstance.IgnoreType = IgnoreType.RemoteApp AndAlso Not String.IsNullOrWhiteSpace(remoteProcess) Then
                                                                                                  strInput = remoteProcess
                                                                                              Else
                                                                                                  strInput = message
                                                                                              End If

                                                                                              If MatchPattern(strInput, strRegexPattern, ignoredClassInstance.BoolRegex, ignoredClassInstance.BoolCaseSensitive) Then
                                                                                                  ' Use lock to safely update shared state (_strIgnoredPattern and ParentForm.longNumberOfIgnoredLogs)
                                                                                                  SyncLock lockObj
                                                                                                      If Not matchFound Then
                                                                                                          _strIgnoredPattern = strRegexPattern
                                                                                                          matchFound = True

                                                                                                          boolInternalRecordLog = ignoredClassInstance.BoolRecordLog

                                                                                                          IgnoredStats.AddOrUpdate(strRegexPattern, Function(key As String) New IgnoredStatsEntry With {.Hits = 1, .LastEvent = Now}, Function(key As String, oldValue As IgnoredStatsEntry)
                                                                                                                                                                                                                                          Interlocked.Increment(oldValue.Hits)
                                                                                                                                                                                                                                          oldValue.LastEvent = Now
                                                                                                                                                                                                                                          Return oldValue
                                                                                                                                                                                                                                      End Function)

                                                                                                          state.Stop()
                                                                                                          If ParentForm IsNot Nothing Then ParentForm.Invoke(Sub() Interlocked.Increment(longNumberOfIgnoredLogs))
                                                                                                      End If
                                                                                                  End SyncLock
                                                                                              End If
                                                                                          End If
                                                                                      End Sub)

                If matchFound Then strIgnoredPattern = _strIgnoredPattern
                boolRecordIgnoredLog = boolInternalRecordLog
                Return matchFound
            Catch ex As Exception
                AddToLogList(Nothing, $"{strQuote}{strFailedPattern}{strQuote} failed to be processed.")
                Return False
            End Try
        End Function

        Private Sub AddToLogList(strTimeStampFromServer As String, strSourceIP As String, strHostname As String, strRemoteProcess As String, strLogText As String, boolIgnored As Boolean, boolAlerted As Boolean, strPriorityString As String, strRawLogText As String, strAlertText As String, alertType As AlertType, strIgnoredPattern As String, boolRecordIgnoredLog As Boolean, rowGUID As Guid)
            Dim currentDate As Date = Now.ToLocalTime
            Dim serverDate As Date

            If String.IsNullOrWhiteSpace(strTimeStampFromServer) Then
                serverDate = currentDate
            Else
                Try
                    serverDate = ParseTimestamp(strTimeStampFromServer)
                Catch ex As FormatException
                    serverDate = currentDate
                    AddToLogList(Nothing, $"Unable to parse timestamp {strQuote}{strTimeStampFromServer.Trim}{strQuote}.")
                End Try
            End If

            If Not boolIgnored Then
                ParentForm.Logs.Invoke(Sub()
                                           If Not boolAlerted Then strAlertText = Nothing

                                           Dim newItem As MyDataGridViewRow = MakeDataGridRow(serverTimeStamp:=serverDate,
                                                         dateObject:=currentDate,
                                                         strTime:=currentDate.ToString,
                                                         strSourceAddress:=strSourceIP,
                                                         strHostname:=strHostname,
                                                         strRemoteProcess:=strRemoteProcess,
                                                         strLog:=strLogText,
                                                         strLogType:=strPriorityString,
                                                         boolAlerted:=boolAlerted,
                                                         strRawLogText:=strRawLogText.Trim,
                                                         strAlertText:=strAlertText,
                                                         AlertType:=alertType,
                                                         dataGrid:=ParentForm.Logs)

                                           newItem.GUID = rowGUID
                                           ParentForm.Logs.Rows.Add(newItem)
                                       End Sub)
                If ParentForm.intSortColumnIndex = 0 And ParentForm.sortOrder = SortOrder.Descending Then InitializeMyDataGridViewRowComparer.InitializeMyDataGridViewRowComparer(ParentForm.Logs, ParentForm.intSortColumnIndex, ListSortDirection.Descending)

                ParentForm.NotifyIcon.Text = $"Free SysLog{vbCrLf}Last log received at {currentDate}."
                ParentForm.UpdateLogCount()

                ParentForm.Invoke(Sub()
                                      ParentForm.BtnSaveLogsToDisk.Enabled = True
                                      ParentForm.SelectLatestLogEntry()
                                  End Sub)
            ElseIf boolIgnored Then
                If My.Settings.recordIgnoredLogs Or boolRecordIgnoredLog Then
                    Dim NewIgnoredItem As MyDataGridViewRow = MakeDataGridRow(serverTimeStamp:=serverDate,
                                                                              dateObject:=currentDate,
                                                                              strTime:=currentDate.ToString,
                                                                              strSourceAddress:=strSourceIP,
                                                                              strHostname:=strHostname,
                                                                              strRemoteProcess:=strRemoteProcess,
                                                                              strLog:=strLogText,
                                                                              strLogType:=strPriorityString,
                                                                              boolAlerted:=boolAlerted,
                                                                              strRawLogText:=strRawLogText.Trim,
                                                                              strAlertText:=strAlertText,
                                                                              AlertType:=alertType,
                                                                              dataGrid:=ParentForm.Logs
                                                                             )
                    NewIgnoredItem.IgnoredPattern = strIgnoredPattern

                    If ParentForm.IgnoredLogs.Count < My.Settings.LimitNumberOfIgnoredLogs Then
                        ParentForm.IgnoredLogs.Add(NewIgnoredItem)
                    Else
                        While ParentForm.IgnoredLogs.Count >= My.Settings.LimitNumberOfIgnoredLogs
                            ParentForm.IgnoredLogs.TryRemoveAt(0)
                        End While

                        ParentForm.IgnoredLogs.Add(NewIgnoredItem)
                    End If

                    If My.Settings.recordIgnoredLogs Then
                        ParentForm.LblNumberOfIgnoredIncomingLogs.Text = $"Number of Ignored Incoming Logs: {ParentForm.IgnoredLogs.Count:N0}"
                    Else
                        ParentForm.ZerooutIgnoredLogsCounterToolStripMenuItem.Enabled = True
                        ParentForm.LblNumberOfIgnoredIncomingLogs.Text = $"Number of Ignored Incoming Logs: {longNumberOfIgnoredLogs:N0}"
                    End If

                    SyncLock IgnoredLogsAndSearchResultsInstanceLockObject
                        If IgnoredLogsAndSearchResultsInstance IsNot Nothing Then IgnoredLogsAndSearchResultsInstance.AddIgnoredDatagrid(NewIgnoredItem)
                    End SyncLock

                    ParentForm.Invoke(Sub() ParentForm.ClearIgnoredLogsToolStripMenuItem.Enabled = True)
                Else
                    ParentForm.LblNumberOfIgnoredIncomingLogs.Text = $"Number of Ignored Incoming Logs: {longNumberOfIgnoredLogs:N0}"
                End If
            End If
        End Sub

        Private Function ParensBalanced(strInput As String) As Boolean
            Dim depth As Integer = 0

            For Each ch As Char In strInput
                If ch = "("c Then
                    depth += 1
                ElseIf ch = ")"c Then
                    depth -= 1
                End If

                If depth < 0 Then Return False
            Next

            Return depth = 0
        End Function

        Private Function ProcessEmbeddedCommands(strInput As String) As String
            If Not ParensBalanced(strInput) Then Return strInput
            If Not embeddedCommandParsingCheck.IsMatch(strInput) Then Return strInput

            Dim strFunctionName, strInnerValue, strBefore As String
            Dim strOriginalInput As String = strInput
            Dim match As Match
            Dim byteIterationGuard As Byte = 0

            While True
                ' IF must be handled before the simple command regex so nested arguments
                ' are split correctly and only the selected result is evaluated.
                Dim ifMatch As Match = Regex.Match(strInput, "\\bIF\\s*\\(", RegexOptions.IgnoreCase)

                If ifMatch.Success Then
                    Dim openParen As Integer = strInput.IndexOf("("c, ifMatch.Index)
                    Dim closeParen As Integer = FindMatchingParen(strInput, openParen)

                    If closeParen >= 0 Then
                        Dim arguments As List(Of String) =
                            SplitTopLevelArguments(strInput.Substring(openParen + 1, closeParen - openParen - 1))

                        If arguments.Count = 3 Then
                            Dim conditionExpression As String = arguments(0).Trim()
                            Dim conditionResult As String = ProcessEmbeddedCommands(conditionExpression)
                            Dim boolCondition As Boolean = Not String.IsNullOrWhiteSpace(conditionResult)
                            Dim selectedExpression As String = If(boolCondition, arguments(1).Trim(), arguments(2).Trim())
                            Dim selectedResult As String

                            ' Reuse the condition value when the true result repeats the same expression.
                            If boolCondition AndAlso selectedExpression.Equals(conditionExpression, StringComparison.OrdinalIgnoreCase) Then
                                selectedResult = conditionResult
                            Else
                                selectedResult = ProcessEmbeddedCommands(selectedExpression)
                            End If

                            strInput = strInput.Remove(ifMatch.Index, closeParen - ifMatch.Index + 1).
                                               Insert(ifMatch.Index, selectedResult)
                            Continue While
                        End If
                    End If
                End If

                match = embeddedCommandParsingRegEx.Match(strInput)

                If Not match.Success Then Exit While

                byteIterationGuard += 1

                If byteIterationGuard >= 20 Then
                    ' Prevent infinite loops in case of unforeseen issues with the regex or input.
                    AddToLogList(Nothing, $"Embedded command processing exceeded maximum iterations. Possible malformed input. The rule that caused it was... {strOriginalInput}")
                    Exit While
                End If

                strFunctionName = match.Groups(1).Value.ToUpperInvariant().Trim()
                strInnerValue = match.Groups(2).Value

                Select Case strFunctionName
                    Case "UPPER", "UPPERCASE"
                        strInnerValue = strInnerValue.ToUpperInvariant()
                    Case "LOWER", "LOWERCASE"
                        strInnerValue = strInnerValue.ToLowerInvariant()
                    Case "TRIM"
                        strInnerValue = strInnerValue.Trim()
                    Case "NSLOOKUP"
                        strInnerValue = IpToHostname(strInnerValue)
                    Case "SECONDSTOTIME"
                        strInnerValue = SecondsToTime(strInnerValue)
                End Select

                strBefore = strInput

                ' Replace exactly this match with its inner content, reducing nesting by 1.
                strInput = strInput.Remove(match.Index, match.Length).Insert(match.Index, strInnerValue)

                If strInput.Equals(strBefore, StringComparison.OrdinalIgnoreCase) Then
                    AddToLogList(Nothing, $"Embedded command processing made no progress; stopping to avoid loop. The rule that caused it was... {strOriginalInput}")
                    Exit While
                End If
            End While

            Return strInput
        End Function

        Private Function FindMatchingParen(value As String, openParen As Integer) As Integer
            Dim depth As Integer = 0
            Dim inString As Boolean = False
            Dim index As Integer = openParen

            While index < value.Length
                Dim ch As Char = value(index)

                If ch = """"c Then
                    If inString AndAlso index + 1 < value.Length AndAlso value(index + 1) = """"c Then
                        index += 1
                    Else
                        inString = Not inString
                    End If
                ElseIf Not inString Then
                    If ch = "("c Then
                        depth += 1
                    ElseIf ch = ")"c Then
                        depth -= 1
                        If depth = 0 Then Return index
                    End If
                End If

                index += 1
            End While

            Return -1
        End Function

        Private Function SplitTopLevelArguments(value As String) As List(Of String)
            Dim arguments As New List(Of String)
            Dim depth As Integer = 0
            Dim inString As Boolean = False
            Dim argumentStart As Integer = 0
            Dim index As Integer = 0

            While index < value.Length
                Dim ch As Char = value(index)

                If ch = """"c Then
                    If inString AndAlso index + 1 < value.Length AndAlso value(index + 1) = """"c Then
                        index += 1
                    Else
                        inString = Not inString
                    End If
                ElseIf Not inString Then
                    If ch = "("c Then
                        depth += 1
                    ElseIf ch = ")"c Then
                        depth -= 1
                    ElseIf ch = ","c AndAlso depth = 0 Then
                        arguments.Add(value.Substring(argumentStart, index - argumentStart))
                        argumentStart = index + 1
                    End If
                End If

                index += 1
            End While

            arguments.Add(value.Substring(argumentStart))
            Return arguments
        End Function

        Private Function SecondsToTime(strInput As String) As String
            Dim totalSeconds As Long
            If Not Long.TryParse(strInput, totalSeconds) Then Return strInput
            If totalSeconds = 0 Then Return "0s"

            Dim maxSeconds As Long = TimeSpan.MaxValue.Ticks \ TimeSpan.TicksPerSecond
            If totalSeconds < -maxSeconds OrElse totalSeconds > maxSeconds Then Return strInput

            Dim isNegative As Boolean = totalSeconds < 0
            Dim duration As TimeSpan = TimeSpan.FromSeconds(Math.Abs(totalSeconds))
            Dim parts As New List(Of String)(4)

            If duration.Days > 0 Then parts.Add($"{duration.Days}d")
            If duration.Hours > 0 Then parts.Add($"{duration.Hours}h")
            If duration.Minutes > 0 Then parts.Add($"{duration.Minutes}m")
            If duration.Seconds > 0 Then parts.Add($"{duration.Seconds}s")

            Dim strPartsSplitter As String = If(My.Settings.IncludeCommasInDHMS, ", ", " ")

            Return If(isNegative, "-", "") & String.Join(strPartsSplitter, parts)
        End Function

        Private Function ProcessReplacements(input As String) As String
            Dim regExObject As Regex
            Dim strRegexPattern, strReplaceWith As String
            Dim regExGroupCollection As GroupCollection

            For Each item As ReplacementsClass In replacementsList.GetSnapshot
                Try
                    strRegexPattern = If(item.BoolRegex, item.StrReplace, Regex.Escape(item.StrReplace).Replace("\ ", " "))
                    regExObject = GetCachedRegex(ReplacementsRegexCache, strRegexPattern, item.BoolCaseSensitive)
                    strReplaceWith = item.StrReplaceWith

                    If strReplaceWith.CaseInsensitiveContains("$replace") Then
                        strReplaceWith = item.StrReplaceWith.Replace("$replace", item.StrReplace, StringComparison.OrdinalIgnoreCase)
                    End If

                    If regExObject.IsMatch(input) Then
                        regExGroupCollection = regExObject.Match(input).Groups

                        If regExGroupCollection.Count > 0 Then
                            For index As Integer = 0 To regExGroupCollection.Count - 1
                                ' Handle the indexed group
                                strReplaceWith = GetCachedRegex(ReplacementsRegexCache, Regex.Escape($"${index}"), False).Replace(strReplaceWith, regExGroupCollection(index).Value)

                                ' Handle the named group
                                If Not String.IsNullOrEmpty(regExGroupCollection(index).Name) Then
                                    strReplaceWith = GetCachedRegex(ReplacementsRegexCache, Regex.Escape($"$({regExGroupCollection(index).Name})"), True).Replace(strReplaceWith, regExGroupCollection(regExGroupCollection(index).Name).Value)
                                End If
                            Next
                        End If

                        strReplaceWith = ProcessEmbeddedCommands(strReplaceWith)

                        input = regExObject.Replace(input, strReplaceWith)
                    End If
                Catch ex As Exception
                End Try
            Next

            Return input
        End Function

        Private Function GetCachedRegex(ByRef regexCache As ConcurrentDictionary(Of String, Regex), pattern As String, Optional boolCaseSensitive As Boolean = True) As Regex
            Dim options As RegexOptions = If(boolCaseSensitive, RegexOptions.Compiled, RegexOptions.Compiled Or RegexOptions.IgnoreCase)
            Return regexCache.GetOrAdd(pattern, Function(p As String) New Regex(p, options))
        End Function

        Private Function IpToHostname(ipAddress As String) As String
            Try
                Dim entry As IPHostEntry = Dns.GetHostEntry(ipAddress)
                Return entry.HostName
            Catch ex As Exception
                ' No PTR record, invalid IP, or DNS failure
                Return ipAddress
            End Try
        End Function

        Private Function ProcessAlerts(strLogText As String, ByRef strOutgoingAlertText As String, strLogDate As String, strSourceIP As String, strRawLogText As String, ByRef alertTypeAsAlertType As AlertType, rowGUID As Guid) As Boolean
            Dim ToolTipIcon As ToolTipIcon = ToolTipIcon.None
            Dim RegExObject As Regex
            Dim strAlertText As String
            Dim regExGroupCollection As GroupCollection

            For Each alert As AlertsClass In alertsList.GetSnapshot
                RegExObject = GetCachedRegex(AlertsRegexCache, If(alert.BoolRegex, alert.StrLogText, Regex.Escape(alert.StrLogText).Replace("\ ", " ")), alert.BoolCaseSensitive)

                If RegExObject.IsMatch(strLogText) Then
                    If alert.alertType = AlertType.Warning Then
                        ToolTipIcon = ToolTipIcon.Warning
                        alertTypeAsAlertType = AlertType.Warning
                    ElseIf alert.alertType = AlertType.ErrorMsg Then
                        ToolTipIcon = ToolTipIcon.Error
                        alertTypeAsAlertType = AlertType.ErrorMsg
                    ElseIf alert.alertType = AlertType.Info Then
                        ToolTipIcon = ToolTipIcon.Info
                        alertTypeAsAlertType = AlertType.Info
                    End If

                    strAlertText = If(String.IsNullOrWhiteSpace(alert.StrAlertText), strLogText, alert.StrAlertText)

                    If alert.BoolRegex And Not String.IsNullOrWhiteSpace(alert.StrAlertText) AndAlso RegExObject.IsMatch(strLogText) Then
                        regExGroupCollection = RegExObject.Match(strLogText).Groups

                        If regExGroupCollection.Count > 0 Then
                            For index As Integer = 0 To regExGroupCollection.Count - 1
                                ' Handle the indexed group
                                strAlertText = GetCachedRegex(AlertsRegexCache, Regex.Escape($"${index}"), False).Replace(strAlertText, regExGroupCollection(index).Value)

                                ' Handle the named group
                                If Not String.IsNullOrEmpty(regExGroupCollection(index).Name) Then
                                    strAlertText = GetCachedRegex(AlertsRegexCache, Regex.Escape($"$({regExGroupCollection(index).Name})"), True).Replace(strAlertText, regExGroupCollection(regExGroupCollection(index).Name).Value)
                                End If
                            Next
                        End If
                    End If

                    strAlertText = strAlertText.Replace("{NewLine}", vbCrLf, StringComparison.OrdinalIgnoreCase).Trim()
                    strAlertText = strAlertText.Replace("{CrLf}", vbCrLf, StringComparison.OrdinalIgnoreCase).Trim()
                    strAlertText = strAlertText.Replace("{NL}", vbCrLf, StringComparison.OrdinalIgnoreCase).Trim()
                    strAlertText = ProcessEmbeddedCommands(strAlertText)

                    Dim boolAlerted As Boolean = False

                    If alert.BoolLimited Then
                        boolAlerted = NotificationLimiter.ShowNotification(strAlertText, ToolTipIcon, strLogText, strLogDate, strSourceIP, strRawLogText, alert.alertType, rowGUID)
                        If My.Settings.ShowAsAlertedEvenIfLimitedByTime Then boolAlerted = True
                    Else
                        boolAlerted = True
                        ShowToastNotification(strAlertText, ToolTipIcon, strLogText, strLogDate, strSourceIP, strRawLogText, alert.alertType, rowGUID)
                    End If

                    If boolAlerted Then strOutgoingAlertText = strAlertText

                    Return boolAlerted
                End If
            Next

            Return False
        End Function
    End Module
End Namespace