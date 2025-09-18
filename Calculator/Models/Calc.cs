
using CalculatorApp.Infastructure;
using System.ComponentModel.DataAnnotations;

namespace Calculator.Models
{
    public class Calc
    {
        [Key]
        [Required(ErrorMessage = "Serial number is required")]
        [StringLength(4, MinimumLength = 4, ErrorMessage = "The serial number must have a length of 4.")]
        [Display(Name = "Serial Number")]
        public string SerialNr { get; set; }

        [Required(ErrorMessage = "The calculator manufacturer is required.")]
        [Display(Name = "Manufacturer")]
        public string Make { get; set; }

        [Required(ErrorMessage = "The calculator model is required.")]
        [Display(Name = "Model")]
        public string Model { get; set; }

        [Required(ErrorMessage = "The number of functions is required.")]
        [Range(315, 640, ErrorMessage = "The number of functions must be between 315 and 640 inclusive.")]
        [Display(Name = "Nr of functions")]
        [VerifyFunctions]
        public int? Functions { get; set; }

        public Calc() { }

        public Calc(string serialNr, string make, string model, int? functions)
        {
            //
            // Name            : Calc(string serialNr, string make, string model, int? functions)
            // Purpose         : Constructs a calculator object with the given properties
            // Reuse           : none
            // Input Parameters: string serialNr, string make, string model, int? functions
            // Output Type     : Calc - new instance
            //
            SerialNr = serialNr;
            Make = make;
            Model = model;
            Functions = functions;
        } // end constructor
    } // end class
} // end namespace
