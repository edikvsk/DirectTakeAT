# Desktop UI autotests

Smoke and regression tests for Direct Take, Direct Convert and Direct Play. The solution uses C#, .NET 6 for Windows, MSTest and FlaUI (UI Automation).

Open `FlaUI.sln` in Visual Studio on Windows. The tests require the corresponding installed applications, SDK COM components and the referenced MediaInfo and NDI libraries. Some scenarios also require licensed features, media devices, network access and application-specific test media.

Machine configuration and test media are environment-specific. `DTDCTestProject/appconfig.json`, test media, logs, build output and test results are excluded from version control. Review the paths and device configuration before running tests on another workstation.

Run individual tests through Visual Studio Test Explorer. Direct Play tests must not run in parallel because they operate on the same application and user settings.
