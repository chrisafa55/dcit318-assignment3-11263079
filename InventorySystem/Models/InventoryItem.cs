using System;
using InventorySystem.Interfaces;

namespace InventorySystem.Models
{
    // Immutable record
    public record InventoryItem(int Id, string Name, int Quantity, DateTime DateAdded) : IInventoryEntity;
}
