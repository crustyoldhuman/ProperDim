<h1 align="center">Welcome to ProperDim</h1>
<br>
<p align="center"><img width="500" src="https://github.com/user-attachments/assets/12571ea6-14e1-425c-8900-483ba4941e69" /></p>

<h4 align="center">Now you can dim your screen, properly.</h4>
&nbsp;

## What is ProperDim?
ProperDim is a **100% free, open-source (GPL-3.0), offline, ad-free** Windows 10/11 system tray screen dimmer built for displays that lack native brightness controls (like HDTVs, HTPC setups, and non-DDC/CI monitors) or still look too bright at 0% hardware brightness. It packs hybrid gamma/RGB software dimming, custom minimum brightness, global hotkeys, and a wake-resilient scheduler into a clean interface that stays out of your way.


<p align="center"><img width="400" src="https://github.com/user-attachments/assets/4a729dc0-3169-47a2-9445-1b186b198765" /></p>

## Is ProperDim for me?
- Are you running 64-bit Windows 10 or Windows 11? ***Then, YES!***
- Are you using an HDTV, HTPC, or non-DDC/CI desktop monitor where Windows has no brightness slider—or where DDC/CI tools like Twinkle Tray or Monitorian can't control your screen? ***Then, YES!***
- Does your monitor's 0% minimum brightness still feel blinding in a dark room, and you want to dim your screen lower without an orange tint? ***Then, YES!***
- Are you looking for a clean, open-source alternative to paid, ad-supported, or abandoned software dimmers like CareUEyes, Iris, DimScreen, Dimmer, or Pangobright? ***Then, YES!***
- Do you want to adjust your screen's physical hardware backlight (DDC/CI)? ***Then, NO!*** (ProperDim uses hybrid software gamma/RGB dimming instead.)
- Are you looking for a blue light filter or color-temperature shift like f.lux or Windows Night Light? ***Then, NO!***
- Do you want to adjust your screen's contrast, saturation, or color calibration? ***Then, NO!***
- Do you use multiple screens with one of them being a virtual (wireless) or USB-connected device? ***Then, MAYBE!*** (see <b>Multiple Monitor Support</b> below for details)

## What are the features of ProperDim?

<h3 align="center">Main Controls</h3>

<p>The <b>Controls</b> tab is home to a responsive brightness slider which utilizes a hybrid dimming method that takes advantage of gamma adjustments in tandem with RGB manipulation to bring as accurate of an image as possible without sacrificing how low the brightness goes. Six QuickSet buttons are provided for instant access to common brightness levels. Below these you can find a link to open the <b>Adjust Minimum Brightness</b> settings.</p>
<p align="center"><img width="450" src="https://github.com/user-attachments/assets/182fb54a-04b4-4eea-8818-6ea1cc61d758" /></p>

<h3 align="center">Minimum Brightness</h3>

<p>In the <b>Adjust Minimum Brightness</b> window you can customize the minimum brightness value to whatever you see fit. Having a nice, dark black was important for me and the only way to ensure it was right for every screen was to allow adjustment of the minimum value. If the default setting is too bright or too dark for you, this is where you can dial it in exactly how you want it. The available minimum is <em>quite</em> dark, so be sure to take precautions against blacking out your screen by accident and enable the <b>Hotkeys</b> feature.</p>
<p align="center"><img width="450" src="https://github.com/user-attachments/assets/2d922b0b-e97c-41a0-be91-47dac02134a2" /></p>

<h3 align="center">Automated Schedule</h3>

<p>The <b>Schedule</b> tab allows you to add events to the schedule list which will be automatically triggered when the set time comes to pass. The event list is sorted from top to bottom in chronological order, with upcoming events showing at the top and recently triggered events at the bottom. You can add new events (see next section) by pressing the "<b>+</b>" button on the top right to open the <b>Event Scheduler</b>. The scheduler will fire the last unfired event on system start or awake, making it immune to missing events during shutdown or sleep periods.</p>
<p align="center"><img width="450" src="https://github.com/user-attachments/assets/9f0c781a-c113-439e-9273-33f58789390f" /></p>

<h3 align="center">Adding Events</h3>

<p>The <b>Event Scheduler</b> window provides all the fields required for a valid event. Entry fields for the time of day, brightness level to adjust to, and what days of the week it should trigger on are all presented. Enabling or disabling the 24-hour clock checkbox will convert the time entry fields as well as the events in the schedule to 12 or 24-hour format, respectively. The blue "Eyeball" icon will show you a preview of the brightness level. If you want to edit a previously added event, you can double-click the existing event in the full schedule list.</p>
<p align="center"><img width="450" src="https://github.com/user-attachments/assets/d84ee6dd-f278-49c2-9e27-eed0e32356be" /></p>

<h3 align="center">Hotkeys</h3>

<p>With <b>Hotkeys</b> enabled you can program ProperDim to accept global hotkey commands to increase or decrease your brightness anytime and anywhere without needing to interact with the program directly. When using your assigned hotkeys, adjustments are done in 5% increments by tapping, or by holding down your hotkeys for larger adjustment changes.</p>
<p align="center"><img width="450" src="https://github.com/user-attachments/assets/3d12939f-08ea-4e28-998c-f65fdad70da5" /></p>

<h3 align="center">System Tray Control</h3>
<p>The right-click menu on the system tray icon houses expected program shortcuts as well as the <b>QuickDim</b> widget — an easy-to-access slider that lives directly in the right-click menu. The <b>QuickDim</b> slider works a lot like the windows volume icon widget. When the slider is visible, the scroll wheel adjusts the brightness, so dimming your screen is just one right-click away at all times. Clicking the icon with the left mouse button once will open the main <b>Controls</b> window, and another left-click will close it again.</p>
<p align="center"><img width="450" src="https://github.com/user-attachments/assets/29654779-27fb-40d2-bb94-037dd2ec0bc9" /></p>

<h3 align="center">Options</h3>

<p>The <b>Options</b> tab provides some quality of life program features for the user. Here you can enable auto-start when Windows boots, change the behavior of the "Close" button on the Controls window, and whether to display or hide the main window when ProperDim starts up. You can also swap the left and right mouse click actions on the system tray icon if you'd like the tray menu behavior to match the Windows Volume icon. Finally, there are two red buttons for resetting the displays within the dimming system and clearing the event schedule. With these, you can reset the dimming system if something goes wonky or restart your schedule from a clean slate.</p>
<p align="center"><img width="450" src="https://github.com/user-attachments/assets/3d2a6526-0d7f-48d4-97af-8eac95a46ebc" /></p>

<h3 align="center">Multiple Monitor Support</h3>
<p>Additional screens that are connected via traditional cables (HDMI, etc.) and natively support gamma adjustment are fully supported. This represents the large majority of usage cases, so you should be fine. If you are using a USB cable or wireless methods to connect to your secondary displays, they will likely ignore the first half of the brightness slider entirely. These types of connections will straight up lie to Windows about their capabilities, masquerading as genuine displays when they aren't which makes any "detection" logic unreliable at best. The only real solution I found was maintaining a complete list of displays and their functions on a cloud server for reference which is completely outside the intended scope of the project, so I begrudgingly accepted defeat on this.</p>

## Usage & Licensing

ProperDim is free and open source. You can check out the legal jargon behind that <a href="https://github.com/crustyoldhuman/ProperDim/blob/master/LICENSE">here</a>.

## System Requirements
- Windows 10 and up
- .NET Desktop Runtime 10.0 (x64) [(Direct Download, 57.4 MB)](https://dotnet.microsoft.com/en-us/download/dotnet/thank-you/runtime-desktop-10.0.3-windows-x64-installer)
- Between 7 MB and 140 MB of hard drive space, depending which installation method you use

## Installation & Download
<p align="center">
<a href="https://apps.microsoft.com/detail/9p4lhj799hxm?referrer=appbadge&mode=full" target="_blank"  rel="noopener noreferrer">
	<img src="https://get.microsoft.com/images/en-us%20dark.svg" width="250"/>
</a></p>

Manual Installation/Github Releases: **Full**, **Lite**, & **Portable** Options
- **Full:** The complete package including all Windows dependencies. Grab this if you don't wanna worry about anything (49.9 MB download)
- **Lite:** Nothing but ProperDim itself (7.68 MB download)
- **Portable:** Everything packaged in one <b>.EXE</b>, no install required (64.1 MB download)
<p>The installers are available to download as <b>.EXE</b>'s or compressed in <b>.ZIP</b> format. <b>Right click -> Extract All</b> to unzip these files to access the installer.</p>
<p>Additional setup instructions are provided on the release page as well as in the accompanying Tutorial (readme) file in the installation download.</p>
<h3 align="center">
  <a href="https://github.com/crustyoldhuman/ProperDim/releases"> > > > Click here to download the installer from the Releases page < < < </a>
</h3>
    
## Shameless Plugs
  
<h3><p align="center">Gaming streams</h3>
<p align="center">I stream games no one cares about to a tiny audience on Twitch & YouTube. If you like yammering people, weird games, and custom stream interactions, check me out:
<p align="center"><img width="125" alt="crustyoldhuman avatar" src="https://github.com/user-attachments/assets/355e5690-2f06-4e8f-8d4b-176196535302" /></p>
<p align="center">https://www.youtube.com/@crustyoldhuman</p>
<p align="center">https://www.twitch.tv/crustyoldhuman</p>

<h3><p align="center">ProperHush</h3>
<p align="center">ProperDim's friendly companion. A simple audio controller for taming late-night listening in one click. Calm booming bass with Night Mode or pull quiet dialogue forward with Voice Boost, and automate both in the schedule. (Requires Equalizer APO, bundled with installer)
<p align="center"><img width="400" src="https://github.com/user-attachments/assets/c1bc9e92-6fec-46f7-96d2-dcce73007053" /></p>
<p align="center">GitHub page: https://github.com/crustyoldhuman/ProperHush</p>
<p align="center">Microsoft Store: https://apps.microsoft.com/detail/9mzz3rf6pcsp</p>

<h3><p align="center">Rapt Video Player</h3>
<p align="center">Rapt is a zero-bloat, minimalist media player designed for dark-room viewing, featuring dynamic ambient edge-glow, a tasteful audio visualizer, custom draggable subtitles, and instant hardware upscaling. It's entirely local and privacy-respecting, and can be downloaded and ran offline, or you can bookmark the live github url below. 
<p align="center"><img width="400" src="https://github.com/user-attachments/assets/ceed6421-c216-4131-8fc5-93439bd27c0c" /></p>
<p align="center">Try it right now in your browser, no installation required: https://crustyoldhuman.github.io/Rapt/RaptVideoPlayer.html</p>
<p align="center">GitHub page: https://github.com/crustyoldhuman/Rapt</p>
<p align="center">Microsoft Store: https://apps.microsoft.com/detail/9P074TF9RTJ2</p>

<h3><p align="center">SkyPeek</h3>
<p align="center">A fully featured, compact, efficient, and beautiful weather app that lives right in your PCs system tray. Privacy respecting and free.
<p align="center"><img width="400" src="https://github.com/user-attachments/assets/e8208072-1a0b-4c20-afed-74bae111e8a4" /></p>
<p align="center">GitHub repo: https://github.com/crustyoldhuman/SkyPeek</p>
<p align="center">Microsoft Store: https://apps.microsoft.com/detail/9pk6cb35bsgd</p>

<h3><p align="center">Android Apps</p></h3>

* **📡ReadyRadar:** A highly polished and immediate radar app covering all 50 states in USA. Simple to use, lightning fast, free, no sign ups, no API keys, and advanced features. For Android 10 and up.
  * GitHub: https://github.com/crustyoldhuman/ReadyRadar
* **🎭FeelFile:** An easy way to log and track your emotions on your android phone. Features 100+ emotions, reminder alarms, trends and insights, importing/exporting, and more. For Android 10 and up.
  * GitHub: https://github.com/crustyoldhuman/FeelFile
---
*ProperDim was created with love by [crustyoldhuman](https://github.com/crustyoldhuman)*
