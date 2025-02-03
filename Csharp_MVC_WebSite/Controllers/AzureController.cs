
using Azure;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

using Azure.AI.FormRecognizer.DocumentAnalysis;
using System.Threading.Tasks;
using AnalyzeResult = Azure.AI.FormRecognizer.DocumentAnalysis.AnalyzeResult;
using AnalyzedDocument = Azure.AI.FormRecognizer.DocumentAnalysis.AnalyzedDocument;
using System.IO;
using System.Drawing;

namespace Csharp_MVC_WebSite.Controllers
{
    public class AzureController : Controller
    {
        // GET: Azure
        public async Task<ActionResult> Index()
        {

          
            string fileDir = @"C:\Users\armya\Desktop\PIC\receipt";
            string[] files = Directory.GetFiles(fileDir);
            List<string> result = new List<string>();
            foreach (string file in files)
            {

                Uri uri = new Uri(file);
                result.Add(await ScanReceipt(uri));

            }
            
            ViewBag.result= result ;

            return View();

        }

        private async Task<string> ScanReceipt(Uri uri) { 
            string result = string.Empty ;
            /*
              This code sample shows Prebuilt Receipt operations with the Azure Form Recognizer client library. 

              To learn more, please visit the documentation - Quickstart: Document Intelligence (formerly Form Recognizer) SDKs
              https://learn.microsoft.com/azure/ai-services/document-intelligence/quickstarts/get-started-sdks-rest-api?pivots=programming-language-csharp
            */

            /*
              Remember to remove the key from your code when you're done, and never post it publicly. For production, use
              secure methods to store and access your credentials. For more information, see 
              https://docs.microsoft.com/en-us/azure/cognitive-services/cognitive-services-security?tabs=command-line%2Ccsharp#environment-variables-and-application-configuration
            */
            string endpoint = @"https://armyantdi.cognitiveservices.azure.com/";
            string apiKey = @"c40b6586de2d432bae10604b66d6fe81";

            var credential = new AzureKeyCredential(apiKey);
            var client = new DocumentAnalysisClient(new Uri(endpoint), credential);

            //sample document
            // "https://raw.githubusercontent.com/Azure/azure-sdk-for-python/main/sdk/formrecognizer/azure-ai-formrecognizer/tests/sample_forms/receipt/contoso-receipt.png"
            Uri receiptUri = new Uri("https://th.bing.com/th/id/R.69fcafb7319694560918681660f68f77?rik=mcT5ZUjg0CRGAQ&riu=http%3a%2f%2finvoice.tw%2fnews%2fwp-content%2fuploads%2f2018%2f03%2f%e6%a2%9d%e7%a2%bc%e4%b8%89%e8%81%af%e5%bc%8f.png&ehk=7I3MjlhQPP9DSmEJXqKFx6onNFp5wwiFiKRQ%2b5LF9x8%3d&risl=&pid=ImgRaw&r=0");

            AnalyzeDocumentOperation operation = await client.AnalyzeDocumentFromUriAsync(WaitUntil.Completed, "prebuilt-receipt", receiptUri);

            AnalyzeResult receipts = operation.Value;

            // To see the list of the supported fields returned by service and its corresponding types, consult:
            // https://aka.ms/formrecognizer/receiptfields

            foreach (AnalyzedDocument receipt in receipts.Documents)
            {
                if (receipt.Fields.TryGetValue("MerchantName", out DocumentField merchantNameField))
                {
                    if (merchantNameField.FieldType == DocumentFieldType.String)
                    {
                        string merchantName = merchantNameField.Value.AsString();

                        Console.WriteLine($"Merchant Name: '{merchantName}', with confidence {merchantNameField.Confidence}");
                        result += $"Merchant Name: '{merchantName}', with confidence {merchantNameField.Confidence}";
                    }
                }

                if (receipt.Fields.TryGetValue("TransactionDate", out DocumentField transactionDateField))
                {
                    if (transactionDateField.FieldType == DocumentFieldType.Date)
                    {
                        DateTimeOffset transactionDate = transactionDateField.Value.AsDate();

                        result += $"Transaction Date: '{transactionDate}', with confidence {transactionDateField.Confidence}";
                        Console.WriteLine($"Transaction Date: '{transactionDate}', with confidence {transactionDateField.Confidence}");
                    }
                }

                if (receipt.Fields.TryGetValue("Items", out DocumentField itemsField))
                {
                    if (itemsField.FieldType == DocumentFieldType.List)
                    {
                        foreach (DocumentField itemField in itemsField.Value.AsList())
                        {
                            Console.WriteLine("Item:");
                            result += "Item:";
                            if (itemField.FieldType == DocumentFieldType.Dictionary)
                            {
                                IReadOnlyDictionary<string, DocumentField> itemFields = itemField.Value.AsDictionary();

                                if (itemFields.TryGetValue("Description", out DocumentField itemDescriptionField))
                                {
                                    if (itemDescriptionField.FieldType == DocumentFieldType.String)
                                    {
                                        string itemDescription = itemDescriptionField.Value.AsString();
                                        result += $"  Description: '{itemDescription}', with confidence {itemDescriptionField.Confidence}";
                                        Console.WriteLine($"  Description: '{itemDescription}', with confidence {itemDescriptionField.Confidence}");
                                    }
                                }

                                if (itemFields.TryGetValue("TotalPrice", out DocumentField itemTotalPriceField))
                                {
                                    if (itemTotalPriceField.FieldType == DocumentFieldType.Double)
                                    {
                                        double itemTotalPrice = itemTotalPriceField.Value.AsDouble();
                                        result += $"  Total Price: '{itemTotalPrice}', with confidence {itemTotalPriceField.Confidence}";
                                        Console.WriteLine($"  Total Price: '{itemTotalPrice}', with confidence {itemTotalPriceField.Confidence}");
                                    }
                                }
                            }
                        }
                    }
                }

                if (receipt.Fields.TryGetValue("Total", out DocumentField totalField))
                {
                    if (totalField.FieldType == DocumentFieldType.Double)
                    {
                        double total = totalField.Value.AsDouble();

                        Console.WriteLine($"Total: '{total}', with confidence '{totalField.Confidence}'");
                        result += $"Total: '{total}', with confidence '{totalField.Confidence}'";
                    }
                }
            }
            return result;

        }

        public async Task<JsonResult> myTest() {

            //sleep for 5 sec 
            await Task.Delay(5000);
            return Json(new { message = "ok" },JsonRequestBehavior.AllowGet);
        }
    }
}