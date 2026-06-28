using System;
using System.Collections.Generic;
using System.Text;

namespace MusicStream.Domain
{
    public class Subscription
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty; // free, basic, premium
        public decimal MonthlyPrice { get; set; }
        public string? Description { get; set; }
    }
}