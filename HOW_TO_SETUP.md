# Development Environment Setup Guide 🛠️

This guide will help you set up everything you need to start coding in C#.

## 📋 Prerequisites Check

Before starting, check if you have administrative access to your computer (you'll need it to install software).

## 💻 Step-by-Step Setup

### Step 1: Install .NET SDK (Required)

The .NET SDK is what compiles and runs your C# code.

#### For Windows:
1. Go to [dotnet.microsoft.com/download](https://dotnet.microsoft.com/en-us/download)
2. Download the **.NET 8.0 SDK** (Long Term Support version)
3. Run the installer (`.exe` file)
4. Follow the installation wizard (default settings are fine)
5. Restart your computer when prompted

#### For macOS:
1. Go to [dotnet.microsoft.com/download](https://dotnet.microsoft.com/en-us/download)
2. Download the **.NET 8.0 SDK** for macOS
3. Open the downloaded `.pkg` file
4. Follow the installation instructions
5. You may need to allow installation from unidentified developers in Security & Privacy settings

#### For Linux (Ubuntu/Debian):
```bash
wget https://packages.microsoft.com/config/ubuntu/22.04/packages-microsoft-prod.deb -O packages-microsoft-prod.deb
sudo dpkg -i packages-microsoft-prod.deb
sudo apt-get update
sudo apt-get install -y dotnet-sdk-8.0
```

#### Verify Installation:
Open a terminal/command prompt and type:
```bash
dotnet --version
```
You should see something like `8.0.100`. If you get an error, restart your computer and try again.

### Step 2: Install Visual Studio Code (Recommended Editor)

VS Code is a free, lightweight code editor that works great for C#.

1. Go to [code.visualstudio.com](https://code.visualstudio.com/)
2. Download the version for your operating system
3. Run the installer
4. Launch VS Code after installation

### Step 3: Install C# Extensions in VS Code

Extensions add functionality to VS Code. You'll need these for C# development:

1. Open VS Code
2. Click on the Extensions icon in the left sidebar (or press `Ctrl+Shift+X`)
3. Search for and install these extensions:
   - **C# Dev Kit** by Microsoft (this includes everything you need)
   - **C# Extensions** by JosKreativ (adds useful snippets)
   - **Code Runner** by Jun Han (to run code quickly)

Alternative: Open the terminal in VS Code (`Ctrl+``) and run:
```bash
code --install-extension ms-dotnettools.csdevkit
code --install-extension josKreativ.code-runner
```

### Step 4: Install Git (Optional but Recommended)

Git helps you manage your code and clone this repository.

#### Windows:
1. Download from [git-scm.com](https://git-scm.com/download/win)
2. Run the installer (default settings are fine)

#### macOS:
```bash
# Install via Homebrew (recommended)
brew install git

# Or download from git-scm.com
```

#### Linux (Ubuntu/Debian):
```bash
sudo apt-get update
sudo apt-get install git
```

#### Verify Git Installation:
```bash
git --version
```

### Step 5: Clone This Repository

Now let's get the course materials on your computer:

1. Open a terminal/command prompt
2. Navigate to where you want to store the course:
   ```bash
   # Windows example
   cd C:\Users\YourName\Documents\
   
   # macOS/Linux example
   cd ~/Documents/
   ```
3. Clone the repository:
   ```bash
   git clone https://github.com/YOUR_USERNAME/csharp-beginners-course.git
   ```
4. Navigate into the course folder:
   ```bash
   cd csharp-beginners-course
   ```

### Step 6: Test Your Setup

Let's verify everything works by running a simple program:

1. Open VS Code
2. Click `File > Open Folder` and select the `csharp-beginners-course` folder
3. Navigate to `module-01-fundamentals/examples/`
4. Open `HelloWorld.cs`
5. Press `Ctrl+F5` to run without debugging, or:
   - Open the terminal in VS Code (`Ctrl+``)
   - Navigate to the examples folder:
     ```bash
     cd module-01-fundamentals/examples
     ```
   - Run the program:
     ```bash
     dotnet run HelloWorld.cs
     ```

If you see "Hello, World!" printed, congratulations! Your setup is complete! 🎉

## 🐛 Troubleshooting Common Issues

### Issue: 'dotnet' is not recognized as a command
**Solution:** Restart your computer after installing .NET SDK. If problem persists, add .NET to your PATH manually.

### Issue: Can't run scripts in PowerShell (Windows)
**Solution:** Run PowerShell as Administrator and execute:
```bash
Set-ExecutionPolicy RemoteSigned
```

### Issue: VS Code doesn't show IntelliSense (code suggestions)
**Solution:** Make sure you've opened a folder (not individual files) and the C# extension is installed.

### Issue: "A task is already running" error
**Solution:** Close all terminals in VS Code and open a new one.

### Issue: Permission denied when installing on macOS/Linux
**Solution:** Use `sudo` before the installation command, or check file permissions.

## 🎯 Alternative: Online Development (No Installation)

If you can't install software on your computer, use these online editors:

1. **.NET Fiddle** - [dotnetfiddle.net](https://dotnetfiddle.net/)
   - Best for small code snippets
   - No account required

2. **Replit** - [replit.com](https://replit.com/)
   - Full development environment in browser
   - Create a free account

3. **GitHub Codespaces** - [github.com/features/codespaces](https://github.com/features/codespaces)
   - Full VS Code in browser
   - Requires GitHub account (free tier available)

## 📱 Keyboard Shortcuts Cheat Sheet

### VS Code (Windows/Linux)
- `Ctrl + `` - Open terminal
- `Ctrl + S` - Save file
- `Ctrl + Shift + P` - Command palette
- `Ctrl + F5` - Run without debugging
- `F5` - Run with debugging
- `Ctrl + /` - Comment/uncomment line

### VS Code (macOS)
- `Cmd + `` - Open terminal
- `Cmd + S` - Save file
- `Cmd + Shift + P` - Command palette
- `Cmd + F5` - Run without debugging
- `F5` - Run with debugging
- `Cmd + /` - Comment/uncomment line

## ✅ Setup Checklist

- [ ] .NET SDK installed and `dotnet --version` works
- [ ] VS Code installed
- [ ] C# Dev Kit extension installed
- [ ] Git installed (optional)
- [ ] Repository cloned locally
- [ ] Successfully ran HelloWorld.cs

---

**Need help?** Open an issue on GitHub or start a discussion. We're here to help! 
