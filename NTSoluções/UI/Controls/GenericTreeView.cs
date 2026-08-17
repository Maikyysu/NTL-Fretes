using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using System.ComponentModel;

namespace NTSoluções.UI.Controls
{
    public class AppTreeView<T> : TreeView
    {
        private bool _isLoading = false;

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Func<T, string> NodeTextSelector { get; set; } = t => t?.ToString() ?? "";

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Func<T, IEnumerable<T>> ChildrenSelector { get; set; } = t => Enumerable.Empty<T>();

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Func<T, ContextMenuStrip>? ContextMenuBuilder { get; set; }


        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Action<T>? AddChildAction { get; set; }


        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Action<T>? EditNodeAction { get; set; }


        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Action<T>? DeleteNodeAction { get; set; }


        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool EnableCheckBoxesWithPropagation { get; set; } = false;

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Func<T, bool>? IsPreChecked { get; set; }

        public AppTreeView()
        {
            AfterCheck += AppTreeView_AfterCheck;
            NodeMouseClick += AppTreeView_NodeMouseClick;
        }

        public void LoadTree(IEnumerable<T> rootItems)
        {
            _isLoading = true; BeginUpdate();
            Nodes.Clear(); foreach (var item in rootItems)
            {
                Nodes.Add(BuildNode(item));
            }
            EndUpdate();
            _isLoading = false;
        }

        private TreeNode BuildNode(T item)
        {
            var node = new TreeNode(NodeTextSelector(item))
            {
                Tag = item,
                Checked = this.CheckBoxes && EnableCheckBoxesWithPropagation && (IsPreChecked?.Invoke(item) ?? false)
            };

            foreach (var child in ChildrenSelector(item))
            {
                node.Nodes.Add(BuildNode(child));
            }
            if (ContextMenuBuilder != null) node.ContextMenuStrip = ContextMenuBuilder(item);

            else BuildDefaultContextMenu(item, node);

            return node;
        }

        private void BuildDefaultContextMenu(T item, TreeNode node)
        {
            var menu = new ContextMenuStrip();
            if (AddChildAction != null)
            {
                var addItem = new ToolStripMenuItem("Adicionar Subserviço");
                addItem.Click += (s, e) => AddChildAction(item); menu.Items.Add(addItem);
            }

            if (EditNodeAction != null)
            {
                var editItem = new ToolStripMenuItem("Editar Nó");
                editItem.Click += (s, e) => EditNodeAction(item);
                menu.Items.Add(editItem);
            }

            if (DeleteNodeAction != null)
            {
                var deleteItem = new ToolStripMenuItem("Remover Nó");
                deleteItem.Click += (s, e) => DeleteNodeAction(item); menu.Items.Add(deleteItem);
            }

            if (menu.Items.Count > 0) node.ContextMenuStrip = menu;
        }

        private void AppTreeView_AfterCheck(object? sender, TreeViewEventArgs e)
        {
            if (_isLoading || e.Action == TreeViewAction.Unknown) return;
            if (!EnableCheckBoxesWithPropagation) return;

            _isLoading = true;

            BeginUpdate(); SetCheckedRecursive(e.Node, e.Node.Checked);
            EndUpdate(); _isLoading = false;
        }

        private void SetCheckedRecursive(TreeNode node, bool isChecked)
        {

            foreach (TreeNode child in node.Nodes)
            {
                child.Checked = isChecked;
                SetCheckedRecursive(child, isChecked);
            }
        }

        private void AppTreeView_NodeMouseClick(object? sender, TreeNodeMouseClickEventArgs e)
        {
            SelectedNode = e.Node;
        }
    }
}