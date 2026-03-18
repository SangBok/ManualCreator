using System;
using System.Collections.Generic;
using System.IO;

namespace ManualCreator
{
    public class TroubleshootingManualExample
    {
        public static void CreateAndSaveExample()
        {
            var manualEntries = new List<DefError>
            {
                new DefError
                {
                    ErrorCode = 301001,
                    ErrorName = "InterlockActionNotDefined",
                    Description = "This error occurs when an interlock action is not properly defined in the system configuration.",
                    Images = new List<DefError.ManualImage>
                    {
                        new DefError.ManualImage
                        {
                            FilePath = "images/interlock_error.png",
                            Caption = "Interlock configuration error message",
                            AltText = "Interlock configuration error screenshot",
                            Width = 800,
                            Height = 400
                        }
                    },
                    Steps = new List<DefError.TroubleshootingStep>
                    {
                        new DefError.TroubleshootingStep
                        {
                            StepNumber = 1,
                            Action = "Check the interlock configuration file for missing or incorrect action definitions.",
                            ExpectedResult = "All required interlock actions should be properly defined.",
                            Notes = "Common issues include missing action parameters or incorrect action types.",
                            StepImages = new List<DefError.ManualImage>
                            {
                                new DefError.ManualImage
                                {
                                    FilePath = "images/interlock_config.png",
                                    Caption = "Example of correct interlock configuration",
                                    AltText = "Interlock configuration example",
                                    Width = 600,
                                    Height = 300
                                }
                            }
                        },
                        new DefError.TroubleshootingStep
                        {
                            StepNumber = 2,
                            Action = "Verify that all referenced interlock actions exist in the system.",
                            ExpectedResult = "All referenced actions should be available in the system.",
                            Notes = "Use the action validation tool to check for missing actions."
                        },
                        new DefError.TroubleshootingStep
                        {
                            StepNumber = 3,
                            Action = "Check the system logs for any related configuration errors.",
                            ExpectedResult = "No configuration errors should be present in the logs.",
                            Notes = "Look for specific error messages related to interlock actions."
                        }
                    },
                    Prevention = "Always validate interlock configurations before deployment and maintain a complete list of available actions.",
                    RelatedErrors = "InterlockNotDefined (301002), InvalidInterlockAction (301003)"
                },
                new DefError
                {
                    ErrorCode = 301002,
                    ErrorName = "InterlockNotDefined",
                    Description = "This error occurs when a required interlock is not defined in the system configuration.",
                    Steps = new List<DefError.TroubleshootingStep>
                    {
                        new DefError.TroubleshootingStep
                        {
                            StepNumber = 1,
                            Action = "Review the system requirements and identify missing interlocks.",
                            ExpectedResult = "All required interlocks should be identified.",
                            Notes = "Check the system documentation for required interlock specifications."
                        },
                        new DefError.TroubleshootingStep
                        {
                            StepNumber = 2,
                            Action = "Add the missing interlock definitions to the configuration.",
                            ExpectedResult = "Configuration should include all necessary interlock definitions.",
                            Notes = "Follow the standard interlock definition format."
                        },
                        new DefError.TroubleshootingStep
                        {
                            StepNumber = 3,
                            Action = "Validate the new interlock configuration.",
                            ExpectedResult = "Configuration validation should pass without errors.",
                            Notes = "Use the configuration validation tool to verify the changes."
                        }
                    },
                    Prevention = "Maintain a comprehensive list of required interlocks and regularly audit the configuration.",
                    RelatedErrors = "InterlockActionNotDefined (301001), InvalidInterlockConfiguration (301004)"
                }
            };

            string filePath = "TroubleshootingManual.xml";
            DefError.SaveToXml(manualEntries, filePath);
            Console.WriteLine($"Troubleshooting manual saved to {filePath}");
        }

        public static void LoadAndDisplayManual()
        {
            string filePath = "TroubleshootingManual.xml";
            var manualEntries = DefError.LoadFromXml(filePath);

            Console.WriteLine("Troubleshooting Manual:");
            foreach (var entry in manualEntries)
            {
                Console.WriteLine($"\nError Code: {entry.ErrorCode}");
                Console.WriteLine($"Error Name: {entry.ErrorName}");
                Console.WriteLine($"Description: {entry.Description}");
                
                if (entry.Images.Count > 0)
                {
                    Console.WriteLine("\nImages:");
                    foreach (var image in entry.Images)
                    {
                        Console.WriteLine($"- {image.Caption} ({image.FilePath})");
                    }
                }

                Console.WriteLine("\nTroubleshooting Steps:");
                foreach (var step in entry.Steps)
                {
                    Console.WriteLine($"\nStep {step.StepNumber}:");
                    Console.WriteLine($"Action: {step.Action}");
                    Console.WriteLine($"Expected Result: {step.ExpectedResult}");
                    Console.WriteLine($"Notes: {step.Notes}");
                    
                    if (step.StepImages.Count > 0)
                    {
                        Console.WriteLine("Step Images:");
                        foreach (var image in step.StepImages)
                        {
                            Console.WriteLine($"- {image.Caption} ({image.FilePath})");
                        }
                    }
                }
                Console.WriteLine($"\nPrevention: {entry.Prevention}");
                Console.WriteLine($"Related Errors: {entry.RelatedErrors}");
                Console.WriteLine(new string('-', 80));
            }
        }

        public static void GenerateHtmlManual()
        {
            string filePath = "TroubleshootingManual.xml";
            var manualEntries = DefError.LoadFromXml(filePath);
            string htmlPath = "TroubleshootingManual.html";

            using (var writer = new StreamWriter(htmlPath))
            {
                writer.WriteLine("<!DOCTYPE html>");
                writer.WriteLine("<html>");
                writer.WriteLine("<head>");
                writer.WriteLine("<title>Troubleshooting Manual</title>");
                writer.WriteLine("<style>");
                writer.WriteLine("body { font-family: Arial, sans-serif; margin: 20px; }");
                writer.WriteLine(".error-entry { margin-bottom: 30px; padding: 20px; border: 1px solid #ddd; border-radius: 5px; }");
                writer.WriteLine(".step { margin: 10px 0; padding: 10px; background-color: #f9f9f9; }");
                writer.WriteLine(".image-container { margin: 15px 0; text-align: center; }");
                writer.WriteLine(".image-caption { font-style: italic; color: #666; margin-top: 5px; }");
                writer.WriteLine("img { max-width: 100%; height: auto; border: 1px solid #ddd; border-radius: 4px; }");
                writer.WriteLine("h1 { color: #333; }");
                writer.WriteLine("h2 { color: #444; }");
                writer.WriteLine("</style>");
                writer.WriteLine("</head>");
                writer.WriteLine("<body>");
                writer.WriteLine("<h1>Troubleshooting Manual</h1>");

                foreach (var entry in manualEntries)
                {
                    writer.WriteLine("<div class='error-entry'>");
                    writer.WriteLine($"<h2>Error {entry.ErrorCode}: {entry.ErrorName}</h2>");
                    writer.WriteLine($"<p><strong>Description:</strong> {entry.Description}</p>");

                    if (entry.Images.Count > 0)
                    {
                        writer.WriteLine("<div class='error-images'>");
                        foreach (var image in entry.Images)
                        {
                            writer.WriteLine("<div class='image-container'>");
                            writer.WriteLine($"<img src='{image.FilePath}' alt='{image.AltText}' width='{image.Width}' height='{image.Height}'>");
                            writer.WriteLine($"<div class='image-caption'>{image.Caption}</div>");
                            writer.WriteLine("</div>");
                        }
                        writer.WriteLine("</div>");
                    }

                    writer.WriteLine("<h3>Troubleshooting Steps:</h3>");

                    foreach (var step in entry.Steps)
                    {
                        writer.WriteLine("<div class='step'>");
                        writer.WriteLine($"<p><strong>Step {step.StepNumber}:</strong> {step.Action}</p>");
                        writer.WriteLine($"<p><strong>Expected Result:</strong> {step.ExpectedResult}</p>");
                        writer.WriteLine($"<p><strong>Notes:</strong> {step.Notes}</p>");

                        if (step.StepImages.Count > 0)
                        {
                            writer.WriteLine("<div class='step-images'>");
                            foreach (var image in step.StepImages)
                            {
                                writer.WriteLine("<div class='image-container'>");
                                writer.WriteLine($"<img src='{image.FilePath}' alt='{image.AltText}' width='{image.Width}' height='{image.Height}'>");
                                writer.WriteLine($"<div class='image-caption'>{image.Caption}</div>");
                                writer.WriteLine("</div>");
                            }
                            writer.WriteLine("</div>");
                        }

                        writer.WriteLine("</div>");
                    }

                    writer.WriteLine($"<p><strong>Prevention:</strong> {entry.Prevention}</p>");
                    writer.WriteLine($"<p><strong>Related Errors:</strong> {entry.RelatedErrors}</p>");
                    writer.WriteLine("</div>");
                }

                writer.WriteLine("</body>");
                writer.WriteLine("</html>");
            }

            Console.WriteLine($"HTML manual generated at {htmlPath}");
        }

        public static void CopyImagesToOutput(string sourceImageDir, string outputImageDir)
        {
            if (!Directory.Exists(outputImageDir))
            {
                Directory.CreateDirectory(outputImageDir);
            }

            var manualEntries = DefError.LoadFromXml("TroubleshootingManual.xml");
            var processedImages = new HashSet<string>();

            foreach (var entry in manualEntries)
            {
                foreach (var image in entry.Images)
                {
                    if (!processedImages.Contains(image.FilePath))
                    {
                        CopyImage(sourceImageDir, outputImageDir, image.FilePath);
                        processedImages.Add(image.FilePath);
                    }
                }

                foreach (var step in entry.Steps)
                {
                    foreach (var image in step.StepImages)
                    {
                        if (!processedImages.Contains(image.FilePath))
                        {
                            CopyImage(sourceImageDir, outputImageDir, image.FilePath);
                            processedImages.Add(image.FilePath);
                        }
                    }
                }
            }
        }

        private static void CopyImage(string sourceDir, string outputDir, string imagePath)
        {
            string sourcePath = Path.Combine(sourceDir, imagePath);
            string outputPath = Path.Combine(outputDir, imagePath);

            string outputDirectory = Path.GetDirectoryName(outputPath);
            if (!Directory.Exists(outputDirectory))
            {
                Directory.CreateDirectory(outputDirectory);
            }

            if (File.Exists(sourcePath))
            {
                File.Copy(sourcePath, outputPath, true);
                Console.WriteLine($"Copied image: {imagePath}");
            }
            else
            {
                Console.WriteLine($"Warning: Image not found: {sourcePath}");
            }
        }
    }
} 