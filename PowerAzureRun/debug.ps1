# this script (no longer) uses [gsudo](https://github.com/gerardog/gsudo)

Push-Location
Set-Location $PSScriptRoot

# no longer needs sudo
powershell {
	param($dir)

	$maxRetries = 20
	$attempt = 0
	$success = $false

	while (-not $success -and $attempt -lt $maxRetries)
	{
		$attempt++
		Write-Host "Attempt $attempt of $maxRetries..." -ForegroundColor Cyan

		try
		{
			# Ensure failures are catchable
			$ErrorActionPreference = 'Stop'

			# Kill PowerToys
			Start-Job { Stop-Process -Name PowerToys* } | Wait-Job > $null

			Start-Sleep -Milliseconds 100

			$ptPath = Join-Path $env:LOCALAPPDATA 'PowerToys'
			$projectName = 'PowerAzureRun'
			$safeProjectName = 'PowerAzureRun'
			$debug = Join-Path $dir 'bin\x64\Debug\net9.0-windows'
			$dest = "$env:LOCALAPPDATA\Microsoft\PowerToys\PowerToys Run\Plugins\$projectName"

			$files = @(
				"Community.PowerToys.Run.Plugin.$safeProjectName.deps.json",
				"Community.PowerToys.Run.Plugin.$safeProjectName.dll",
				"../../../../../AzureSpreadsheetParser/bin/Debug/net9.0/AzureSpreadsheetParser.dll"
				"../../../../../Community.PowerToys.Run.Plugin.PowerAzureRun.UnitTests/bin/Debug/net9.0-windows/DocumentFormat.OpenXml.dll"
				"../../../../../Community.PowerToys.Run.Plugin.PowerAzureRun.UnitTests/bin/Debug/net9.0-windows/DocumentFormat.OpenXml.Framework.dll"
				"../../../../../Community.PowerToys.Run.Plugin.PowerAzureRun.UnitTests/bin/Debug/net9.0-windows/SixLabors.Fonts.dll"
				"../../../../../Community.PowerToys.Run.Plugin.PowerAzureRun.UnitTests/bin/Debug/net9.0-windows/ClosedXML.dll"
				"../../../../../Community.PowerToys.Run.Plugin.PowerAzureRun.UnitTests/bin/Debug/net9.0-windows/ClosedXML.Parser.dll"
				"../../../../../Community.PowerToys.Run.Plugin.PowerAzureRun.UnitTests/bin/Debug/net9.0-windows/Autypo.dll"
				"../../../../../Community.PowerToys.Run.Plugin.PowerAzureRun.UnitTests/bin/Debug/net9.0-windows/Levenshtypo.dll"
				'plugin.json',
				'Images'
				"$safeProjectName.Shared.dll"
			)
			Write-Host "TODO: DynamicPlugin.props might not be working as intended. I don't believe I should have to manually copy `"$safeProjectName.Shared.dll`" over" -ForegroundColor Yellow

			Write-Host "Deploying from: $debug" -ForegroundColor Yellow
			Set-Location $debug

			New-Item -ItemType Directory -Path $dest -Force | Out-Null
			Copy-Item $files $dest -Recurse -Force -ErrorAction Stop

			Start-Process "$ptPath\PowerToys.exe"

			$success = $true
			Write-Host "Deploy succeeded." -ForegroundColor Green
		}
		catch
		{
			if ($attempt -ge $maxRetries)
			{
				Write-Host "All retries exhausted." -ForegroundColor Red
				Write-Host $_

				$_filePath = Join-Path $dest $files[0]
				$fileLocksmithExe = Join-Path $env:LOCALAPPDATA 'PowerToys\WinUI3Apps\PowerToys.FileLocksmithUI.exe'

				Start-Process -FilePath $fileLocksmithExe -ArgumentList @($_filePath)
			}
		}
	}
} -args $PSScriptRoot > $null

Pop-Location
