using System;
using System.Text.Json;
using System.IO;

namespace mod9
{

    public class BankTransConfig {
        public string lang { get; set; }
        public List<string> methods{ get; set; }
        public string confirmation { get; set; }

    }

    public class ConfirmationConfig
    {
        public string en { get; set; }
        public string id { get; set; }
    }

    public class TransferConfig {
        public string transfer { get; set; }
        public int threshold { get; set; }
        public int low_fee { get; set; }
        public int high_fee { get; set; }
    }

    

    public class ConfigFile
    {
        public BankTransConfig bank;
        public ConfirmationConfig confirmation;
        public TransferConfig transfer;
        private const string filePath = "bank_transfer_config.json";

        public ConfigFile()
        {
            this.bank = new BankTransConfig();
            this.confirmation = new ConfirmationConfig();
            this.transfer = new TransferConfig();
        }

        public BankTransConfig()
        {
            try
            {
                ReadConfigFile();
            } catch {
                SetDefault();
                WriteNewConfigFile();
                return;
            }
        }
        private void ReadConfigFile()
        {
            string configJsonData = File.ReadAllText(filePath);
            bank = JsonSerializer.Deserialize<BankTransConfig>(configJsonData);
            confirmation = JsonSerializer.Deserialize<ConfirmationConfig>(configJsonData);
            transfer = JsonSerializer.Deserialize<TransferConfig>(configJsonData);
        }

        private void SetDefault()
        {
            bank = new BankTransConfig()
            {
                lang = "en",
                methods = [ "RTO (real-time)", "SKN", "RTGS", "BI FAST" ]
            };

            transfer = new TransferConfig()
            {
                threshold = 25000000,
                low_fee = 6500,
                high_fee = 15000
            };

            confirmation = new ConfirmationConfig()
            {
                en = "yes",
                id = "ya"
            };
        }

        private void WriteNewConfigFile()
        {
            JsonSerializerOptions options = new JsonSerializerOptions()
            {
                WriteIndented = true,
            };

            string bankJsonString = JsonSerializer.Serialize(bank, options);
            string confirmationJsonString = JsonSerializer.Serialize(confirmation, options);
            string transferJsonString = JsonSerializer.Serialize(transfer, options);
            File.WriteAllText(filePath, bankJsonString);
            File.WriteAllText(filePath, confirmationJsonString);
            File.WriteAllText(filePath, transferJsonString);
        }

        public void Transfer()
        {
            int biayaTransfer = 0;
            int nominalTransfer;

            if (bank.lang == "en")
            {
                Console.WriteLine("Please insert the amount of money to transfer:");
                nominalTransfer = int.Parse(Console.ReadLine());

                if (transfer.threshold <= nominalTransfer)
                {
                    biayaTransfer = transfer.low_fee;
                }
                else
                {
                    biayaTransfer = transfer.high_fee;
                }
                Console.WriteLine("Transfer Fee = " + biayaTransfer + "Total Amount = " + (biayaTransfer + nominalTransfer));
                Console.WriteLine("Transfer Fee = " + biayaTransfer);
                Console.WriteLine("Amount = " + nominalTransfer);
                Console.WriteLine("Select transfer method : ");
                foreach (var item in filePath)
                {
                    Console.WriteLine(bank.methods);
                }

            }

            if (bank.lang == "id")
            {
                Console.WriteLine("Masukan Jumlah uang yang akan di transfer:");
                nominalTransfer = int.Parse(Console.ReadLine());

                if (transfer.threshold <= nominalTransfer)
                {
                    biayaTransfer = transfer.low_fee;
                }
                else
                {
                    biayaTransfer = transfer.high_fee;
                }
                Console.WriteLine("Biaya Transfer= " + biayaTransfer + "Total biaya = " + (biayaTransfer + nominalTransfer));
                Console.WriteLine("Biaya Transfer = " + biayaTransfer);
                Console.WriteLine("Total = " + nominalTransfer);
                Console.WriteLine("Pilih Metode Transfer : ");
                foreach (var item in filePath)
                {
                    Console.WriteLine(bank.methods);
                }
            }
            WriteNewConfigFile();
        }
    }

    class program
    {
        static void Main(string[] args)
        {
            BankTransConfig bankTransConfig = new BankTransConfig();
            TransferConfig transferConfig = new TransferConfig();
            ConfirmationConfig confirmationConfig = new ConfirmationConfig();
            ConfigFile configFile = new ConfigFile();

            Console.WriteLine("Pilih Bahasa\n1. en\n2. id");
            string lang = Console.ReadLine();
            configFile.Transfer();


        }
    }
}


    

