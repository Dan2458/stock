using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using api.Dtos.Stock;
using api.Interfaces;
using api.Mappers;
using api.Models;
using Microsoft.AspNetCore.Mvc;

namespace api.Controllers
{
    [Route("api/stock")]
    [ApiController]
    public class StockController : ControllerBase
    {
        private readonly IStockRepository _stockRepo;

        public StockController(IStockRepository stockRepo) 
        {   
            _stockRepo = stockRepo;
        }

        // 1. GET ALL STOCKS
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var stocks = await _stockRepo.GetAllAsync();
            var stockDto = stocks.Select(s => s.ToStockDto());
            
            return Ok(stockDto);
        } 
        
        // 2. GET STOCK BY ID
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById([FromRoute] int id)
        {
            var stock = await _stockRepo.GetByIdAsync(id);

            if (stock == null)
            {
                return NotFound();
            }

            return Ok(stock.ToStockDto());
        }

        // 3. CREATE STOCK (Smart Endpoint: Accepts single {...} or bulk list [...])
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] JsonElement jsonInput)
        {
            var listToProcess = new List<CreateStockRequestDto>();
            bool isSingleObject = jsonInput.ValueKind == JsonValueKind.Object;

            // Case A: User sent an array/list [...]
            if (jsonInput.ValueKind == JsonValueKind.Array)
            {
                try
                {
                    var dtos = JsonSerializer.Deserialize<List<CreateStockRequestDto>>(jsonInput.GetRawText(), new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                    if (dtos != null) listToProcess.AddRange(dtos);
                }
                catch
                {
                    return BadRequest("Invalid JSON format inside the list.");
                }
            }
            // Case B: User sent a single object {...}
            else if (isSingleObject)
            {
                try
                {
                    var dto = JsonSerializer.Deserialize<CreateStockRequestDto>(jsonInput.GetRawText(), new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                    if (dto != null) listToProcess.Add(dto);
                }
                catch
                {
                    return BadRequest("Invalid JSON object structure.");
                }
            }
            else
            {
                return BadRequest("Payload must be a single JSON object or a valid JSON list.");
            }

            if (!listToProcess.Any())
            {
                return BadRequest("No stock data found in request body.");
            }

            // 🛑 Strict Check for Single Item Duplicates
            if (isSingleObject)
            {
                var singleDto = listToProcess.First();
                var stockExists = await _stockRepo.StockExistsAsync(singleDto.Symbol);
                if (stockExists)
                {
                    return BadRequest($"A stock with the symbol '{singleDto.Symbol}' already exists.");
                }
            }

            var createdStocks = new List<Stock>();

            // Process data through repository
            foreach (var dto in listToProcess)
            {
                // For bulk parsing, we skip existing items so one duplicate doesn't crash the whole 100-item batch
                var stockExists = await _stockRepo.StockExistsAsync(dto.Symbol);
                if (stockExists)
                {
                    continue; 
                }

              //  REPLACE WITH THIS INLINE MAPPING:
var stockModel = new Stock
{
    Symbol = dto.Symbol,
    CompanyName = dto.CompanyName,
    Purchase = dto.Purchase,
    LastDiv = dto.LastDiv,
    Industry = dto.Industry,
    MarketCap = dto.MarketCap
};

await _stockRepo.CreateAsync(stockModel);
                await _stockRepo.CreateAsync(stockModel);
                createdStocks.Add(stockModel);
            }

            // Return 201 Created for a single asset entry
            if (isSingleObject && createdStocks.Any())
            {
                var singleStock = createdStocks.First();
                return CreatedAtAction(nameof(GetById), new { id = singleStock.Id }, singleStock.ToStockDto());
            }

            // Return 200 OK for a bulk execution summary
            return Ok(new { Message = $"Successfully processed {createdStocks.Count} stocks.", Data = createdStocks.Select(s => s.ToStockDto()) });
        }

        // 4. UPDATE EXISTING STOCK
        [HttpPut]
        [Route("{id}")]
        public async Task<IActionResult> Update([FromRoute] int id, [FromBody] UpdateStockRequestDto updateDto)
        {
            var stockModel = await _stockRepo.UpdateAsync(id, updateDto);
            
            if (stockModel == null)
            {
                return NotFound();
            }
            
            return Ok(stockModel.ToStockDto());
        }

        // 5. DELETE EXISTING STOCK
        [HttpDelete]
        [Route("{id}")]
        public async Task<IActionResult> Delete([FromRoute] int id)
        {
            var stockModel = await _stockRepo.DeleteAsync(id);
            
            if (stockModel == null)
            {
                return NotFound();
            }
            
            return Ok(new { message = $"Stock with ID {id} ({stockModel.Symbol}) has been successfully deleted." });
        } 
    }
}