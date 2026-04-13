using System.Windows.Forms;
using System.Xml.Linq;

namespace Vista
{
    public static class XmlTreeBuilder
    {
        public static TreeNode BuildNode(XElement element)
        {
            string text = element.Name.LocalName;

            if (!element.HasElements && !string.IsNullOrWhiteSpace(element.Value))
            {
                text += " = " + element.Value;
            }

            TreeNode node = new TreeNode(text);

            foreach (XElement child in element.Elements())
            {
                node.Nodes.Add(BuildNode(child));
            }

            return node;
        }
    }
}
