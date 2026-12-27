# AeroPass

A lightweight and private password manager that has no connection to any database, only local to your PC.

![AeroPass main window](WinFormDemo/Images/aeropassPic.png)

## Features

- Generate passwords from 10 to 64 characters, with optional uppercase letters, numbers and special characters
- Save passwords you already have
- Passwords are hidden on screen, with a Show/Hide button
- Click an entry to copy its password
- The password file is encrypted using your Windows account

## Requirements

- Windows
- [Git](https://git-scm.com/download/win)
- [.NET Framework 4.7.2 Developer Pack](https://dotnet.microsoft.com/download/dotnet-framework/net472)
- One of:
  - Visual Studio 2022 (17.14 or newer) with the **.NET desktop development** workload
  - A recent version of JetBrains Rider

## Install and run

1. Clone the repository:

   ```
   git clone https://github.com/Roachkinq21/AeroPass.git
   cd AeroPass
   ```

2. Open `WinFormDemo.slnx` in Visual Studio or Rider.
3. Run the `WinFormDemo` project (`F5` in Visual Studio, or the **Run** button in Rider).

After the first build, you can also start the app by double-clicking `WinFormDemo\bin\Debug\WinFormDemo.exe`.

## Try it out

Use made-up passwords while you're testing.

1. **Generate a password:** in the top **Password for** box, type a name such as `GitHub`, choose a length and options, then click **Generate password**.
2. **Add your own:** in the lower panel, fill in both **Password for** and **Password**, then click **Add Password**.
3. **Copy:** click an entry in the list, then paste it into Notepad. Only the password is copied.
4. **Show or hide:** click **Show/Hide** to reveal the passwords, and click it again to hide them.
5. **Delete:** select an entry, click **Delete** and confirm.
6. **Check that it saves:** close the app and open it again. Your entries should still be there.

## Where your passwords are stored

Passwords are saved in `password.dat`, next to `WinFormDemo.exe`. It is encrypted with Windows data protection (DPAPI), so there is no master password to remember.

- Anyone using your Windows account can open the app and see the passwords.
- The file can't be opened from another Windows account or PC, so copying it is not a backup. Reinstalling Windows also makes it unreadable.
- If there is no `password.dat` but there is a plain text `password.txt` next to the app, its entries are imported and `password.txt` is deleted.

## Known issues

This is an early prototype, so don't rely on it for important passwords yet.

- The generator uses `Random`, which is not designed for creating secure passwords.

## Why I made this

There are a few reasons why I chose to develop this program:
- to build my portfolio</br>
    I am a recent graduate with a bachelor's in computer science, and I wish to work in the industry and further develop my own knowledge of coding in a deeper level.
- to find a balance between man-made and agentic coding</br>
    In a world that is being taken over by AI, vibe coding has been infesting the far corners of the internet. While I have a firm stance agains generative AI in a creative space, I do find some merit in agentic AI in the programming space. I want to find the balance of allowing AI to help me code, while still understanding the software I am making. I want to try to avoid vibe coding while still pursuing to make the things that I want faster.
- to allow people an alternative password manager that isn't connected to a database</br>
    I have a massive fear of my data being public information, and I am especially careful with my passwords, not wanting my secure information to be leaked. I wanted to make a simple app that allows users to store their passwords on their personal device.
