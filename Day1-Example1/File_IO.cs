using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace Day1_Example1
{
    public class File_IO
    {
        public void ReadWrite()
        {
            using (FileStream fs = new FileStream(@"C:\P7-Foundation\New1.txt",FileMode.OpenOrCreate, FileAccess.ReadWrite))

            {
                StreamWriter sw = new StreamWriter(fs);
                sw.WriteLine("Hello World");
                sw.WriteLine("New Hello World");
                sw.WriteLine("New New Good Morning");
                string dt1 = DateTime.Now.ToShortDateString();
                sw.WriteLine(dt1);
                sw.Flush();
                sw.Close();
            }

            using (FileStream sf = new FileStream(@"C:\P7-Foundation\New1.txt",
                FileMode.OpenOrCreate, FileAccess.ReadWrite))
            {
                StreamReader sr = new StreamReader(sf);
                Console.WriteLine(sr.ReadToEnd());
                sr.Close();
            }
        }

        public void CreateFolderAndSubFolder()
        {
            string mainFolder = @"C:\P7-Foundation\NewFolderTest\";
            string subFolder = Path.Combine(mainFolder, "SubFolder1");


            if (Directory.Exists(mainFolder))
            {
                Directory.Delete(mainFolder);
                Console.WriteLine("Main Folder Delete becuase it already exixts");
            }
            else
            {
                Directory.CreateDirectory(mainFolder);

                if (!Directory.Exists(subFolder))
                {
                    // Create the subfolder
                    Directory.CreateDirectory(subFolder);
                    Console.WriteLine("Subfolder created.");
                }

                using (FileStream fs = new FileStream(subFolder,
                  FileMode.OpenOrCreate, FileAccess.ReadWrite))

                {
                    StreamWriter sw = new StreamWriter(fs);
                    sw.WriteLine("Hello World");
                    sw.WriteLine("New Hello World");
                    sw.WriteLine("New New Good Morning");
                    string dt1 = DateTime.Now.ToShortDateString();
                    sw.WriteLine(dt1);
                    sw.Flush();
                    sw.Close();
                }

            }
        }
        public void DeleteFiles()
        {
            string fileToDelete = @"C:\P7-Foundation\New1.txt";
            if (File.Exists(fileToDelete))
            {
                File.Delete(fileToDelete);
                Console.WriteLine("File deleted successfully.");
            }
            else
            {
                Console.WriteLine("File not found.");
            }
        }
        public void CopyFiles()
        {

        }
        public void CopyFile_Data()
        {
            string strsource = @"C:\P7-Foundation\NewText1.txt";
            string strtarget = @"C:\P7-Foundation\AAA.txt";
            bool overWrite = true;
            if (File.Exists(strsource) == true)
            {
                File.Copy(strsource, strtarget, overWrite);
            }
            else
            {
                Console.WriteLine("File Doesn't exist");
            }
        }
        public void copy_allfiles()
        {
            string source = @"C:\P7-Foundation\MyTxtFiles1";
            string target = @"C:\P7-Foundation\MyTxtFiles3";
            foreach (var file in Directory.GetFiles(source))
            {
                var targetFile = System.IO.Path.Combine(target, System.IO.Path.GetFileName(file));
                if (!File.Exists(targetFile))
                {
                    File.Copy(file, targetFile);
                }
            }
        }
        //Delete all files in the folder
        public void DeleteOnlyFiles()
        {
            string[] filePaths = Directory.GetFiles(@"C:\P7-Foundation\MyTxtFiles2\");
            foreach (string filePath in filePaths)
                File.Delete(filePath);
        }
        //Delete entire folder
        public void deletecompletefolder()
        {
            string strpath = @"C:\P7-Foundation\MyTxtFiles2";
            if (Directory.Exists(strpath))//if folder exists
            {
                Directory.Delete(strpath, true);//recursive delete (all subdirs, files)
            }
        }
        //Delete Only Sub Folder in a Folder
        public void deleteonlysubfolder()
        {
            DirectoryInfo di = new DirectoryInfo(@"C:\P7-Foundation\MyTxtFiles2\");
            foreach (DirectoryInfo dir in di.GetDirectories())
            {
                foreach (FileInfo file in dir.GetFiles())
                {
                    file.Delete();
                }
                dir.Delete(true);
            }
        }
        //Display all files and folders in the directory
        public void displayallfilesandfolder()
        {
            string[] filePaths = Directory.GetFiles(@"C:\P7-Foundation\MyTxtFiles1\", "*.txt",
        SearchOption.AllDirectories);
            foreach (string filePath in filePaths)
                Console.WriteLine(filePath);
        }
        //Need to create a file with the current date,month,year
        //and extension is AllLogs.txt
        //"08-03-2022_AllLogs.txt" (It should create a new file)
        public void CreateFileExampleWithDate()
        {
            string day1 = DateTime.Now.Day.ToString() + "-" + DateTime.Now.Month.ToString() + "-" + DateTime.Now.Year.ToString();
            string filename = "_AllLogs.txt";
            string sPath = @"C:\P7-Foundation\MyTxtFiles3\" + day1 + filename;
            using (FileStream fs = new FileStream(sPath, FileMode.OpenOrCreate, FileAccess.ReadWrite))
            {
                StreamWriter sw = new StreamWriter(fs);
                sw.WriteLine("Hello World");
                sw.Flush();
                sw.Close();
            }
        }
        public static void Main()
        {
            File_IO f1 = new File_IO();
            //f1.ReadWrite();
            f1.CreateFolderAndSubFolder();
            Console.ReadLine();
        }
    }

}
