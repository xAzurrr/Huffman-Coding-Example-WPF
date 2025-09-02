using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HuffmanCoding_WPF_NAN
{
    internal class HuffmanNode
    {
        // Public Attributes for the HuffmanNode cs
        public char? Character; // ? to allow null for internal nodes 
        public int Occurrences; // how many times the character appears
        public HuffmanNode? LeftChild; // left child
        public HuffmanNode? RightChild; // right child

    }
}
