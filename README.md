# Free SysLog

**A lightweight, no-frills syslog server for Windows.**

Free SysLog is designed for people who need a simple way to collect and view syslog messages from routers, switches, and other network devices—without setting up complex systems like Splunk or Graylog.

## Why I built this

I couldn’t find a good, simple syslog server for Windows that just worked.

So I made one.

## Features

- Real-time syslog message viewing
- Supports standard syslog formats (RFC 5424)
- Powerful regex-based filtering
- Custom alerting with extracted data
- Lightweight — no database, no server setup
- Built specifically for Windows

## Screenshots
<img width="2560" height="1440" alt="image" src="https://github.com/user-attachments/assets/2353cf31-9afa-4e04-a598-05735e52e93d" />

## Getting Started

1. Download the latest release
2. Run the executable
3. Point your device’s syslog output to your PC’s IP (port 514)
4. Logs appear instantly

## Windows SmartScreen Warning

Because this is a free and independently developed tool, it is not code-signed.

- Click **More Info**
- Click **Run Anyway**

This is expected and safe.

## Security & Transparency

This project is fully open source. GitHub Actions now compiles and packages the program, and GitHub Releases hosts the downloads and their SHA-256 checksums.

Previously, I built the program on my own computer and uploaded it myself. You had to take my word that the download came from the source code in this repository. Now you can see which commit a release was built from, read the workflow that built it, and inspect the build logs under the Actions tab. You can also compare the SHA-256 checksum of your download with the one published alongside it.

## System Requirements
Microsoft .NET 10 Desktop Runtime

You can either <a href="https://www.toms-world.org/getdotnet10desktopruntime.php">click here</a> that automatically directs you to the latest version of the .NET 10 Desktop Runtime, or you can execute "winget install Microsoft.DotNet.DesktopRuntime.10" at the command line.
