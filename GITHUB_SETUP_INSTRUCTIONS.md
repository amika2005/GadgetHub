# GitHub Setup Instructions for GadgetHub

## Step 1: Create GitHub Repository

1. **Go to GitHub**: https://github.com
2. **Login** with your credentials:
   - Username: `amika2005`
   - Email: `amikafernando123@gmail.com`
3. **Click on the "+"** icon in the top right corner
4. **Select "New repository"**
5. **Fill in repository details**:
   - Repository name: `GadgetHub`
   - Description: `Complete ASP.NET Core e-commerce platform with Customer, Admin, and Distributor portals`
   - Choose: **Public** (so others can see your work)
   - **DO NOT** check "Add a README file" (we already have one)
   - **DO NOT** add .gitignore (we already have one)
   - **DO NOT** choose a license (can add later if needed)
6. **Click "Create repository"**

## Step 2: Push Your Code to GitHub

After creating the repository, GitHub will show you a page with instructions. Follow these steps:

1. **Open Command Prompt** or **PowerShell** in the GadgetHub_Bishmi folder:
   ```bash
   cd C:\Users\user\Downloads\GadgetHub\GadgetHub_Bishmi
   ```

2. **Add the remote repository** (replace `YOUR_USERNAME` with `amika2005`):
   ```bash
   git remote add origin https://github.com/amika2005/GadgetHub.git
   ```

3. **Verify the remote was added**:
   ```bash
   git remote -v
   ```

4. **Push to GitHub**:
   ```bash
   git push -u origin master
   ```

5. **If prompted for username and password**:
   - Username: `amika2005`
   - Password: **Use your GitHub Personal Access Token** (not your regular password)
     - To create a token: Go to GitHub Settings → Developer settings → Personal access tokens → Tokens (classic) → Generate new token

## Step 3: Verify Everything Works

1. **Go to your repository**: https://github.com/amika2005/GadgetHub
2. **Check that all files are there** (should see 298 files)
3. **Verify the README.md displays properly**
4. **Check that the .gitignore file is present**

## Step 4: Update README with GitHub Information

Once pushed, you can add a badge to your README:

1. **Edit the README.md file** on GitHub or locally
2. **Add this section near the top** (after the title):
   ```markdown
   ## 🌐 Repository
   
   [![GitHub stars](https://img.shields.io/github/stars/amika2005/GadgetHub?style=social)](https://github.com/amika2005/GadgetHub/stargazers)
   [![GitHub forks](https://img.shields.io/github/forks/amika2005/GadgetHub?style=social)](https://github.com/amika2005/GadgetHub/network)
   [![GitHub issues](https://img.shields.io/github/issues/amika2005/GadgetHub)](https://github.com/amika2005/GadgetHub/issues)
   [![GitHub license](https://img.shields.io/github/license/amika2005/GadgetHub)](https://github.com/amika2005/GadgetHub/blob/main/LICENSE)
   ```

## Troubleshooting

### If "git push" fails with authentication error:
1. **Create a Personal Access Token**:
   - Go to GitHub → Settings → Developer settings → Personal access tokens → Tokens (classic)
   - Click "Generate new token"
   - Give it a name (e.g., "GadgetHub Upload")
   - Select scopes: `repo` (full control of private repositories)
   - Click "Generate token"
   - **Copy the token immediately** (you won't see it again)

2. **Use the token instead of password** when prompted

### If you get "remote origin already exists" error:
```bash
git remote remove origin
git remote add origin https://github.com/amika2005/GadgetHub.git
git push -u origin master
```

## Next Steps

After successfully pushing to GitHub:

1. **Share your repository**: https://github.com/amika2005/GadgetHub
2. **Add it to your portfolio/resume**
3. **Consider adding a LICENSE file** (MIT License is popular for open source)
4. **Add more detailed documentation** if needed
5. **Set up GitHub Pages** if you want to host documentation

## Quick Commands Summary

```bash
# Navigate to project
cd C:\Users\user\Downloads\GadgetHub\GadgetHub_Bishmi

# Add remote
git remote add origin https://github.com/amika2005/GadgetHub.git

# Push to GitHub
git push -u origin master
```

Your GadgetHub project will then be available at: **https://github.com/amika2005/GadgetHub**
