using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Albertus.Domain.Models;

namespace Albertus.Domain.DTOs
{
    public class ReceberVendasDTO
    {
        public List<int> Ids { get; set; }
        public FormaPag FormaPagamento { get; set; }
    }
}