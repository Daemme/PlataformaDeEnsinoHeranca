using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PlataformaDeEnsinoHeranca.Entities
{
    abstract class Lesson
    {
        public string Title { get; set; }
        public Lesson() { }
        public Lesson(string title) { Title = title; }
        public abstract int Duration();
    }
}
