using System;
using System.Collections.Generic;
using System.Text;

namespace ADO.NET_CRUD_.Entity
{
    public class Wallet
    {
        public int Id { get; set; }
        public string? Holder { get; set; }
        public decimal? Balance { get; set; }

        public override string ToString()
        {
            return $"Id: {Id}, Holder: {Holder}, Balance: {Balance}C";
        }
    }
}
