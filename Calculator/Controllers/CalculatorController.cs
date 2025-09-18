using Microsoft.AspNetCore.Mvc;
using Calculator.Models;

namespace Calculator.Controllers
{
    public class CalculatorController : Controller
    {
        public IActionResult Index()
        {
            //
            // Name            : IActionResult Index()
            // Purpose         : Displays a list of all calculators
            // Reuse           : Repository.Calculators
            // Input Parameters: none
            // Output Type     : IActionResult - returns the index view with calculator list
            //
            return View(Repository.Calculators);
        } // end method

        [HttpGet]
        public IActionResult Create()
        {
            //
            // Name            : IActionResult Create()
            // Purpose         : Displays the form for creating a new calculator
            // Reuse           : View()
            // Input Parameters: none
            // Output Type     : IActionResult - returns the create view
            //
            return View();
        } // end method

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Calc calculator)
        {
            //
            // Name            : IActionResult Create(Calc calculator)
            // Purpose         : Handles the submission of a new calculator
            // Reuse           : Repository.AddCalculator()
            // Input Parameters: Calc calculator - calculator object submitted from the form
            // Output Type     : IActionResult - returns the view with success message if valid
            //
            if (ModelState.IsValid)
            {
                Repository.AddCalculator(calculator);
                ViewBag.SuccessMessage = $"Calculator with Serial number {calculator.SerialNr} successfully added.";
                return View(calculator);
            }
            return View();
        } // end method

        [HttpGet]
        public IActionResult Delete(string id)
        {
            //
            // Name            : IActionResult Delete(string id)
            // Purpose         : Displays the calculator to be deleted
            // Reuse           : Repository.GetBySerialNr()
            // Input Parameters: string id - the serial number of the calculator to delete
            // Output Type     : IActionResult - returns the delete view with calculator details
            //
            var calc = Repository.GetBySerialNr(id);
            return View(calc);
        } // end method

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(Calc calc)
        {
            //
            // Name            : IActionResult Delete(Calc calc)
            // Purpose         : Handles the deletion of a calculator
            // Reuse           : Repository.RemoveCalculator()
            // Input Parameters: Calc calc - the calculator object to remove
            // Output Type     : IActionResult - returns the view with success message
            //
            Repository.RemoveCalculator(calc.SerialNr);
            ViewBag.SuccessMessage = $"Calculator with Serial number {calc.SerialNr} successfully deleted.";
            return View();
        } // end method

        [HttpGet]
        public IActionResult Details(string id)
        {
            //
            // Name            : IActionResult Details(string id)
            // Purpose         : Displays details of a specific calculator
            // Reuse           : Repository.GetBySerialNr()
            // Input Parameters: string id - the serial number of the calculator to view
            // Output Type     : IActionResult - returns details view if found, otherwise 404
            //
            var calc = Repository.GetBySerialNr(id);
            if (calc != null)
            {
                return View(calc);
            }
            return NotFound();
        } // end method

        [HttpGet]
        public IActionResult Edit(string id)
        {
            //
            // Name            : IActionResult Edit(string id)
            // Purpose         : Displays the form for editing a calculator
            // Reuse           : Repository.GetBySerialNr()
            // Input Parameters: string id - the serial number of the calculator to edit
            // Output Type     : IActionResult - returns the edit view
            //
            var calc = Repository.GetBySerialNr(id);
            return View(calc);
        } // end method

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(Calc calculator)
        {
            //
            // Name            : IActionResult Edit(Calc calculator)
            // Purpose         : Handles the update of a calculator’s details
            // Reuse           : Repository.UpdateCalculator()
            // Input Parameters: Calc calculator - calculator object with updated values
            // Output Type     : IActionResult - returns the view with success message if valid
            //
            if (ModelState.IsValid)
            {
                Repository.UpdateCalculator(calculator);
                ViewBag.SuccessMessage = $"Calculator with Serial number {calculator.SerialNr} successfully updated.";
                return View(calculator);
            }
            return View(calculator);
        } // end method
    } // end class
} // end namespace
