using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace HuffmanCoding_WPF_NAN
{
    public partial class MainWindow : Window
    {
        private void GenerateCodes(HuffmanNode node, string code, Dictionary<char, string> codes)
        {
            if (node == null)
            {
                return; // if the node is null, return
            }

            if (node.Character != null)
            {
                codes[node.Character.Value] = code;
            }

            GenerateCodes(node.LeftChild,  code + "0", codes);
            GenerateCodes(node.RightChild, code + "1", codes);
        }
        public MainWindow()
        {
            InitializeComponent();
        }

        private void BTN_Encode_Click(object sender, RoutedEventArgs e)
        {
            string input = TXTB_Input.Text; // gets the input from the user that is saved in the TXTB_Input TextBox

            if (input == "Enter text to encode" || string.IsNullOrEmpty(input))
            {
                input = ""; // if the TXTB_Input TextBox is empty, set input to an empty string
                TB_Result.Text = "Please enter Something or go to hell";
                return;     // if the input is empty, return and do not proceed with the code

            }
            else
            {
                TB_Result.Text = ""; // if the input is not empty, clear the TB_Result TextBox
                TXTB_Input.Text = ""; // clear the TXTB_Input TextBox
            }

            Dictionary<char, int> freqencies = new Dictionary<char, int>(); // erstellen eine Dictionary, die die frequenzen der zeichen speichert damit man sie später verwerdeb kann
            foreach (char character in input) // für jedes element in input 
            {
                if (freqencies.ContainsKey(character))
                {
                    freqencies[character]++; // wenn das zeichen schon in der dictionary ist, wird die frequenz um 1 erhöht
                }
                else
                {
                    freqencies[character] = 1; // wenn der character noch nicht in der dictionary ist wird er mit dem wert 1 hinzugefügt (also der erste auftretende character)
                }
            }

            List<HuffmanNode> nodes = new List<HuffmanNode>();
            foreach (var pair in freqencies)
            {
                nodes.Add(new HuffmanNode // erstellt eine neue HuffmanNode für jedes zeichen und fügt sie der nodes Liste hinzu
                {
                    Character = pair.Key,
                    Occurrences = pair.Value,
                });
            }

            while (nodes.Count > 1)
            {
                nodes = nodes.OrderBy(_nodes => _nodes.Occurrences).ToList(); // sortiert die nodes Liste nach der Anzahl der Vorkommen

                HuffmanNode left = nodes[0]; // tut den ersten knoten in die Variable left stecken
                HuffmanNode right = nodes[1]; // tut den zweiten knoten in die Variable right stecken

                HuffmanNode parent = new HuffmanNode // erstellt einen neuen Knoten, der die beiden Knoten links und rechts zusammenfasst
                {
                    Character   = null,
                    Occurrences = left.Occurrences + right.Occurrences, // die Anzahl der Vorkommen ist die Summe der beiden Knoten
                    LeftChild   = left,
                    RightChild  = right
                };

                nodes.Remove(left);  // entfernt den linken Knoten aus der Liste
                nodes.Remove(right); // entfernt den rechten Knoten aus der Liste
                nodes.Add(parent);   // fügt den neuen Knoten der Liste hinzu
            }

            HuffmanNode root = nodes[0]; // der letzte Knoten in der Liste ist der Wurzelknoten des Huffman-Baums

            Dictionary<char, string> codes = new Dictionary<char, string>(); // erstellt eine Dictionary, die die Codes für jedes Zeichen speichert
            GenerateCodes(root, "", codes); // ruft die GenerateCodes Methode auf, um die Codes zu generieren

            string encoded = "";
            foreach (char character in input)
            {
                encoded += codes[character] + " "; // für jedes Zeichen im Input wird der entsprechende Code aus der Dictionary geholt und an den encoded String angehängt
            }

            string codeTable = string.Join("\n", codes.Select(pair => pair.Key + ": " + pair.Value)); // erstellt eine Tabelle mit den Codes für jedes Zeichen
            TB_Result.Text = "Huffman Code: \n" + codeTable + "\n\nEncoded Text: " + encoded; // zeigt die Tabelle und den codierten Text im TB_Result TextBox an
        }
    }
}