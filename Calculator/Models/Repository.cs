using System.Collections.Generic;
using System.Linq;

namespace Calculator.Models
{
    public class Repository
    {
        private static List<Calc> calculators = new List<Calc>() {
            new Calc {SerialNr = "1001", Make = "Casio", Model="fx-991EX", Functions=552},
            new Calc {SerialNr = "1002", Make = "Casio", Model="fx-991EX PLUS", Functions=417},
            new Calc {SerialNr = "1003", Make = "Texas Instruments", Model="TI-30XS", Functions=300},
            new Calc {SerialNr = "1004", Make = "Sharp", Model="EL-W535T", Functions=422},
            new Calc {SerialNr = "1005", Make = "Hp", Model="300s+", Functions=315},
            new Calc {SerialNr = "1006", Make = "Canon", Model="F-789SGA", Functions=605},
            new Calc {SerialNr = "1007", Make = "Casio", Model="fx-82MS", Functions=240},
            new Calc {SerialNr = "1008", Make = "Texas Instruments", Model="TI-36X Pro", Functions=400},
            new Calc {SerialNr = "1009", Make = "Sharp", Model="EL-W506T", Functions=640},
            new Calc {SerialNr = "1010", Make = "CTIfree", Model="UL-991ED PLUS", Functions=417}
        };

        public static IEnumerable<Calc> Calculators => calculators;

        public static void AddCalculator(Calc calculator)
        {
            // Name            : void AddCalculator(Calc calculator)
            // Purpose         : Adds a new calculator to the repository
            // Reuse           : calculators.Add()
            // Input Parameters: Calc calculator - the calculator object to add
            // Output Type     : void
            calculators.Add(calculator);
        } // end method

        public static Calc? GetBySerialNr(string serialNr)
        {
            // Name            : Calc? GetBySerialNr(string serialNr)
            // Purpose         : Retrieves a calculator based on its serial number
            // Reuse           : calculators.FirstOrDefault()
            // Input Parameters: string serialNr - the serial number of the calculator
            // Output Type     : Calc? - the calculator object if found, otherwise null
            return calculators.FirstOrDefault(c => c.SerialNr == serialNr);
        } // end method

        public static void RemoveCalculator(string serialNr)
        {
            // Name            : void RemoveCalculator(string serialNr)
            // Purpose         : Removes a calculator from the repository
            // Reuse           : GetBySerialNr(), calculators.Remove()
            // Input Parameters: string serialNr - the serial number of the calculator to remove
            // Output Type     : void
            var calc = GetBySerialNr(serialNr);
            if (calc != null)
            {
                calculators.Remove(calc);
            }
        } // end method

        public static void UpdateCalculator(Calc updatedCalc)
        {
            // Name            : void UpdateCalculator(Calc updatedCalc)
            // Purpose         : Updates the details of an existing calculator
            // Reuse           : GetBySerialNr()
            // Input Parameters: Calc updatedCalc - the calculator object with updated details
            // Output Type     : void
            var existing = GetBySerialNr(updatedCalc.SerialNr);
            if (existing != null)
            {
                existing.Make = updatedCalc.Make;
                existing.Model = updatedCalc.Model;
                existing.Functions = updatedCalc.Functions;
            }
        } // end method
    } // end class
} // end namespace
