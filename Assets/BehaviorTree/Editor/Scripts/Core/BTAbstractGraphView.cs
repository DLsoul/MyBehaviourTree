using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEditor.Experimental.GraphView;
using UnityEngine.UIElements;

namespace MyBT
{
	public class BTAbstractGraphView : GraphView
	{
		protected BTAbstractGraphView()
		{
			var styleSheet = StylesheetUtils.Load("DefaultEditorWindowGrid");
			styleSheets.Add(styleSheet);

			SetupZoom(ContentZoomer.DefaultMinScale, ContentZoomer.DefaultMaxScale);

			this.AddManipulator(new ContentDragger());
			this.AddManipulator(new SelectionDragger());
			this.AddManipulator(new RectangleSelector());

			var grid = new GridBackground();
			grid.StretchToParentSize();
			Insert(0, grid);
		}

		protected virtual void ClearNodesAndEdges()
		{
			nodes.ForEach(node => RemoveElement(node));
			edges.ForEach(edge => RemoveElement(edge));
		}
	}
}
