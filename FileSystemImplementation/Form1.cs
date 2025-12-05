using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;

namespace FileSystemImplementation
{
    public partial class Form1 : Form
    {
        //Holds the directory the user is currently viewing
        private string currentPath = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);

        public Form1()
        {
            InitializeComponent();
            LoadDirectory(currentPath); //Start the program on the Desktop
            SetupPlaceholder(); //Sets up the placeholder text for the input box
        }

        //Invalid characters for Windows file names
        private readonly char[] invalidChars = Path.GetInvalidFileNameChars();

        //Displays file/folder properties
        private void ShowProperties(string fullPath)
        {
            try
            {
                FileAttributes attrs = File.GetAttributes(fullPath);

                if (attrs.HasFlag(FileAttributes.Directory))
                {
                    DirectoryInfo di = new DirectoryInfo(fullPath);

                    MessageBox.Show(
                        $"Folder Name: {di.Name}\n" +
                        $"Created: {di.CreationTime}\n" +
                        $"Modified: {di.LastWriteTime}\n" +
                        $"Attributes: {di.Attributes}",
                        "Folder Properties");
                }
                else
                {
                    FileInfo fi = new FileInfo(fullPath);

                    MessageBox.Show(
                        $"File Name: {fi.Name}\n" +
                        $"Size: {fi.Length} bytes\n" +
                        $"Created: {fi.CreationTime}\n" +
                        $"Modified: {fi.LastWriteTime}\n" +
                        $"Attributes: {fi.Attributes}",
                        "File Properties");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error reading properties:\n" + ex.Message);
            }
        }

        //Loads all files and folders from the given path into the list box for display
        private void LoadDirectory(string path)
        {
            try
            {
                listBox1.Items.Clear(); //Remove old items
                currentPath = path;     //Update the current path label
                lblPath.Text = "Current Path: " + currentPath;

                //First load subdirectories
                string[] directories = Directory.GetDirectories(path);
                foreach (string dir in directories)
                {
                    //Adds "[Folder] foldername" to list
                    listBox1.Items.Add("[Folder] " + Path.GetFileName(dir));
                }

                //Loads files
                string[] files = Directory.GetFiles(path);
                foreach (string file in files)
                {
                    //Adds "[File] filename" to list
                    listBox1.Items.Add("[File] " + Path.GetFileName(file));
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading directory:\n" + ex.Message);
            }
        }

        //When a folder is selected, open it and show the contents. When a file
        //is selected, open a message showing the contents.
        private void btnOpen_Click(object sender, EventArgs e)
        {
            if (listBox1.SelectedItem == null)
            {
                MessageBox.Show("Please select a file or folder.");
                return;
            }


            string item = listBox1.SelectedItem.ToString();

            //Is it a folder?
            if (item.StartsWith("[Folder] "))
            {
                //Get folder name
                string folderName = item.Replace("[Folder] ", "");
                string fullPath = Path.Combine(currentPath, folderName);

                //Nav into folder
                LoadDirectory(fullPath);
            }
            else
            {
                string fileName = item.Replace("[File] ", "");
                string fullPath = Path.Combine(currentPath, fileName);

                try
                {
                    //Show file properties before opening
                    ShowProperties(fullPath);

                    string content = File.ReadAllText(fullPath);
                    MessageBox.Show(content, "File Contents");
                }
                catch (FileNotFoundException)
                {
                    MessageBox.Show("File not found. It may have been moved or deleted.");
                }
                catch (UnauthorizedAccessException)
                {
                    MessageBox.Show("Permission denied. Cannot open this file.");
                }
                catch (IOException ioex)
                {
                    MessageBox.Show("File is in use or unavailable:\n" + ioex.Message);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error opening file:\n" + ex.Message);
                }
            }
        }

        //Checks for invalid file name characters
        private bool IsValidName(string name)
        {
            return !string.IsNullOrWhiteSpace(name) && !name.Any(c => invalidChars.Contains(c));
        }

        //Creates a new folder in the current directory
        private void btnCreateFolder_Click(object sender, EventArgs e)
        {
            // Ignore if placeholder is active
            if (isPlaceholderActive || string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Enter a folder name first.");
                return;
            }

            string folderName = txtName.Text.Trim();
            string fullPath = Path.Combine(currentPath, folderName);

            try
            {
                if (!IsValidName(folderName))
                {
                    MessageBox.Show("Folder name contains invalid characters.");
                    return;
                }

                if (Directory.Exists(fullPath))
                {
                    MessageBox.Show("A folder with this name already exists.");
                    return;
                }

                Directory.CreateDirectory(fullPath);
                LoadDirectory(currentPath);
            }
            catch (UnauthorizedAccessException)
            {
                MessageBox.Show("Permission denied. Cannot create folder here.");
            }
            catch (IOException ioex)
            {
                MessageBox.Show("Disk or I/O error:\n" + ioex.Message);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error creating folder:\n" + ex.Message);
            }
        }

        //Creates a new text file in the current folder
        private void btnCreateFile_Click(object sender, EventArgs e)
        {
            //Ignore if placeholder is active
            if (isPlaceholderActive || string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Enter a file name first.");
                return;
            }

            string fileName = txtName.Text.Trim();

            if (!fileName.EndsWith(".txt"))
            {
                MessageBox.Show("For simplicity, please end your file with .txt");
                return;
            }

            string fullPath = Path.Combine(currentPath, fileName);

            try
            {
                if (!IsValidName(fileName))
                {
                    MessageBox.Show("File name contains invalid characters.");
                    return;
                }

                if (File.Exists(fullPath))
                {
                    MessageBox.Show("A file with this name already exists.");
                    return;
                }

                //Supports large file creation (1MB test)
                byte[] data = new byte[1024 * 1024]; //1MB file
                File.WriteAllBytes(fullPath, data);

                LoadDirectory(currentPath);
            }
            catch (UnauthorizedAccessException)
            {
                MessageBox.Show("Permission denied. Cannot create file here.");
            }
            catch (IOException ioex)
            {
                MessageBox.Show("Disk or I/O error:\n" + ioex.Message);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error creating file:\n" + ex.Message);
            }
        }

        /// <summary>
        /// Grouped Functions: SetupPlaceholder(), RemovePlaceholder(), ShowPlaceholder()
        /// Purpose: Creates placeholder text for the input box in the main form
        /// </summary>
        private string placeholderText = "Type name of new file/folder here"; //Placeholder text
        private bool isPlaceholderActive = true;

        //Sets up the placeholder text and event handlers
        private void SetupPlaceholder()
        {
            txtName.Text = placeholderText;
            txtName.ForeColor = Color.Gray;

            txtName.GotFocus += RemovePlaceholder;
            txtName.LostFocus += ShowPlaceholder;
        }

        //Removes placeholder text when the user clicks the input box and/or there's text
        private void RemovePlaceholder(object sender, EventArgs e)
        {
            if (isPlaceholderActive)
            {
                txtName.Text = "";
                txtName.ForeColor = Color.White;
                isPlaceholderActive = false;
            }
        }

        //Shows placeholder text if input box is not clicked and is empty
        private void ShowPlaceholder(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                txtName.Text = placeholderText;
                txtName.ForeColor = Color.Gray;
                isPlaceholderActive = true;
            }
        }

        //Delete the selected file/folder
        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (listBox1.SelectedItem == null)
            {
                MessageBox.Show("Please select something to delete.");
                return;
            }

            string item = listBox1.SelectedItem.ToString();

            if (item.StartsWith("[Folder] "))
            {
                string folderName = item.Replace("[Folder] ", "");
                string fullPath = Path.Combine(currentPath, folderName);

                try
                {
                    //Deletes folder and all contents
                    Directory.Delete(fullPath, true);
                    LoadDirectory(currentPath);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error deleting folder:\n" + ex.Message);
                }
            }
            else
            {
                string fileName = item.Replace("[File] ", "");
                string fullPath = Path.Combine(currentPath, fileName);

                try
                {
                    File.Delete(fullPath);
                    LoadDirectory(currentPath);
                }
                catch (UnauthorizedAccessException)
                {
                    MessageBox.Show("Permission denied. Cannot delete item.");
                }
                catch (IOException ioex)
                {
                    MessageBox.Show("Cannot delete. File may be in use or disk I/O issue:\n" + ioex.Message);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error deleting item:\n" + ex.Message);
                }
            }
        }

        //Go up one directory level (aka to the parent folder)
        private void btnBack_Click(object sender, EventArgs e)
        {
            try
            {
                string parent = Directory.GetParent(currentPath)?.FullName;

                if (parent == null)
                {
                    MessageBox.Show("Already at the root directory.");
                    return;
                }

                LoadDirectory(parent);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error navigating back:\n" + ex.Message);
            }
        }

        //Rename the selected file or folder
        private void btnRename_Click(object sender, EventArgs e)
        {
            if (listBox1.SelectedItem == null)
            {
                MessageBox.Show("Select a file or folder to rename.");
                return;
            }

            string item = listBox1.SelectedItem.ToString();
            string oldPath = "";

            //Checks to see if it's a folder or file
            if (item.StartsWith("[Folder] "))
            {
                string folderName = item.Replace("[Folder] ", "");
                oldPath = Path.Combine(currentPath, folderName);
            }
            else
            {
                string fileName = item.Replace("[File] ", "");
                oldPath = Path.Combine(currentPath, fileName);
            }

            //Asks for new name
            string newName = Microsoft.VisualBasic.Interaction.InputBox(
                "Enter new name:",
                "Rename",
                Path.GetFileName(oldPath)
            ).Trim();

            if (string.IsNullOrWhiteSpace(newName))
            {
                MessageBox.Show("Rename cancelled or invalid name.");
                return;
            }

            string newPath = Path.Combine(currentPath, newName);

            try
            {
                if (!IsValidName(newName))
                {
                    MessageBox.Show("Invalid name. Contains illegal characters.");
                    return;
                }

                if (File.Exists(newPath) || Directory.Exists(newPath))
                {
                    MessageBox.Show("An item with that name already exists.");
                    return;
                }

                if (Directory.Exists(oldPath))
                    Directory.Move(oldPath, newPath);
                else
                    File.Move(oldPath, newPath);

                LoadDirectory(currentPath);
                MessageBox.Show("Rename successful!");
            }
            catch (UnauthorizedAccessException)
            {
                MessageBox.Show("Permission denied. Cannot rename this item.");
            }
            catch (IOException ioex)
            {
                MessageBox.Show("File may be open or network drive unavailable:\n" + ioex.Message);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error renaming item:\n" + ex.Message);
            }
        }

        //Txt files are able to be edited
        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (listBox1.SelectedItem == null)
            {
                MessageBox.Show("Select a file to edit.");
                return;
            }

            string item = listBox1.SelectedItem.ToString();

            if (item.StartsWith("[Folder] "))
            {
                MessageBox.Show("Cannot edit folders. Select a file.");
                return;
            }

            string fileName = item.Replace("[File] ", "");
            string fullPath = Path.Combine(currentPath, fileName);

            try
            {
                //Opens file content in an input box
                string currentContent = File.ReadAllText(fullPath);

                string newContent = Microsoft.VisualBasic.Interaction.InputBox(
                    "Edit file contents:",
                    "Edit File",
                    currentContent
                );

                //Saves new content
                File.WriteAllText(fullPath, newContent);
                MessageBox.Show("File updated!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error editing file:\n" + ex.Message);
            }
        }

        private void txtName_TextChanged(object sender, EventArgs e) { }

        private void Form1_Load(object sender, EventArgs e) { }
    }
}