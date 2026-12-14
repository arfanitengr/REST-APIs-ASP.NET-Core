using Ecommerce.Data;
using Ecommerce.Models;
using Ecommerece.DTOs;
using Microsoft.EntityFrameworkCore;
using System;

namespace Ecommerce.Services;

public class ProductService
{
	private readonly AppDbContext _context;
	public ProductService(AppDbContext context)
	{
		_context = context;
	}

	public async Task<List<ProductResponseDTO>> GetAll()
	{
		var products = await _context.Products.Select(p => new ProductResponseDTO
		{
			Id = p.Id,
			Name = p.Name,
			Price = p.Price
		}).ToListAsync();

		return products;
	}

	public async Task<ProductResponseDTO?> GetById(int id) 
	{
		var product = await _context.Products.Where(p => p.Id == id)
			.Select(p => new ProductResponseDTO
			{
				Id = p.Id,
				Name = p.Name,
				Price = p.Price
			}).FirstOrDefaultAsync();

		return product;
	}

	public async Task<ProductResponseDTO> Create(ProductRequestDTO dto) 
	{
		var product = new Product
		{ 
			Name = dto.Name,
			Price = dto.Price
		};

		_context.Products.Add(product);

		await _context.SaveChangesAsync();

		var productResponse = new ProductResponseDTO
		{
			Id = product.Id,
			Name = product.Name,
			Price = product.Price
		};

		return productResponse;
	}


	public async Task<bool> Update(int id, ProductRequestDTO requestDTO) 
	{
		var product = await _context.Products.FindAsync(id);

		if (product == null)
		{
			return false;
		}

		product.Name = requestDTO.Name; // equalant to product.setName(requestDTO.getName()) in java
		product.Price = requestDTO.Price;

		await _context.SaveChangesAsync();

		return true;

	}

	public async Task<bool> Delete(int id) 
	{
		var product = await _context.Products.FindAsync(id); // equalant to repo.findById(id).orElse(null) in spring boot

		if (product == null)
			return false;

		_context.Products.Remove(product); // marks the entity for deletion

		await _context.SaveChangesAsync(); // executes delete query

		return true;

	}


}
