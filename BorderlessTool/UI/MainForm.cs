using BorderlessTool.Core;

namespace BorderlessTool.UI;

/// <summary>
/// UI: lista de ventanas + acciones. Solo llama a Core; no conoce
/// NativeMethods ni ningún tipo de Win32Interop salvo, indirectamente,
/// DarkTitleBar (que es puramente estética, sobre nuestra propia ventana).
/// </summary>
internal sealed class MainForm : Form
{
    private readonly ListView _listView;
    private readonly Label _statusLabel;
    private readonly Button _applyButton;
    private readonly Button _restoreButton;

    private List<ManagedWindow> _windows = new();

    public MainForm()
    {
        Text = "Borderless Tool";
        MinimumSize = new Size(600, 420);
        Size = new Size(760, 540);
        StartPosition = FormStartPosition.CenterScreen;
        BackColor = Theme.Background;
        ForeColor = Theme.TextPrimary;
        Font = Theme.FontBase;
        Padding = new Padding(20);

        Icon = ExtractOwnIcon();

        var header = BuildHeader();
        var listPanel = BuildListPanel(out _listView);
        var footer = BuildFooter(out _statusLabel, out _applyButton, out _restoreButton);

        Controls.Add(listPanel);
        Controls.Add(footer);
        Controls.Add(header);

        Load += (_, _) => RefreshList();
    }

    protected override void OnHandleCreated(EventArgs e)
    {
        base.OnHandleCreated(e);
        DarkTitleBar.Enable(Handle);
    }

    private static Icon ExtractOwnIcon()
    {
        return Icon.ExtractAssociatedIcon(Application.ExecutablePath) ?? SystemIcons.Application;
    }

    // ---- Construcción de la UI ----

    private Panel BuildHeader()
    {
        var panel = new Panel { Dock = DockStyle.Top, Height = 56 };

        var title = new Label
        {
            Text = "Borderless Tool",
            Font = Theme.FontTitle,
            ForeColor = Theme.TextPrimary,
            AutoSize = true,
            Location = new Point(0, 10),
        };

        var refreshButton = ButtonFactory.Create("⟳  Actualizar", primary: false);
        refreshButton.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        refreshButton.Click += (_, _) => RefreshList();
        panel.Resize += (_, _) => refreshButton.Location = new Point(panel.Width - refreshButton.Width, 8);

        panel.Controls.Add(title);
        panel.Controls.Add(refreshButton);
        return panel;
    }

    private Panel BuildListPanel(out ListView listView)
    {
        // Panel "borde" (1px) + panel "tarjeta" para simular un contorno fino
        // sin depender de BorderStyle nativo, que no respeta el tema oscuro.
        var border = new Panel { Dock = DockStyle.Fill, BackColor = Theme.Border, Padding = new Padding(1) };
        var card = new Panel { Dock = DockStyle.Fill, BackColor = Theme.Surface };

        listView = new ListView
        {
            Dock = DockStyle.Fill,
            View = View.Details,
            OwnerDraw = true,
            HeaderStyle = ColumnHeaderStyle.Nonclickable,
            GridLines = false,
            FullRowSelect = true,
            MultiSelect = false,
            BorderStyle = BorderStyle.None,
            BackColor = Theme.Surface,
            ForeColor = Theme.TextPrimary,
            Font = Theme.FontBase,
        };

        listView.Columns.Add("Proceso", 160);
        listView.Columns.Add("Título", 400);
        listView.Columns.Add("Estado", 110);

        // Aumenta la altura de fila asignando un ImageList "vacío" con la
        // altura deseada: truco habitual de WinForms, ListView no expone
        // RowHeight directamente en View.Details.
        var rowHeightList = new ImageList { ImageSize = new Size(1, 30) };
        rowHeightList.Images.Add(new Bitmap(1, 30));
        listView.SmallImageList = rowHeightList;

        listView.DrawColumnHeader += DrawColumnHeader;
        listView.DrawItem += (_, e) => e.DrawDefault = false;
        listView.DrawSubItem += DrawSubItem;
        // Se referencia vía "sender" (no captura la variable "listView", que
        // es un parámetro out y no puede capturarse dentro de una lambda).
        listView.Resize += (sender, _) => AdjustColumns((ListView)sender!);
        listView.SelectedIndexChanged += (_, _) => UpdateButtonStates();

        card.Controls.Add(listView);
        border.Controls.Add(card);
        return border;
    }

    private Panel BuildFooter(out Label statusLabel, out Button applyButton, out Button restoreButton)
    {
        var panel = new Panel { Dock = DockStyle.Bottom, Height = 52 };

        statusLabel = new Label
        {
            AutoSize = false,
            Dock = DockStyle.Fill,
            ForeColor = Theme.TextSecondary,
            Font = Theme.FontSmall,
            TextAlign = ContentAlignment.MiddleLeft,
        };

        var buttonRow = new FlowLayoutPanel
        {
            Dock = DockStyle.Right,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            FlowDirection = FlowDirection.RightToLeft,
            WrapContents = false,
        };

        applyButton = ButtonFactory.Create("Aplicar borderless", primary: true);
        restoreButton = ButtonFactory.Create("Revertir", primary: false);

        applyButton.Click += (_, _) => ApplyToSelected();
        restoreButton.Click += (_, _) => RestoreSelected();

        buttonRow.Controls.Add(applyButton); // RightToLeft: el primero añadido queda más a la derecha
        buttonRow.Controls.Add(restoreButton);

        panel.Controls.Add(statusLabel);
        panel.Controls.Add(buttonRow);
        return panel;
    }

    // ---- Dibujo del ListView ----

    private static void DrawColumnHeader(object? sender, DrawListViewColumnHeaderEventArgs e)
    {
        using var background = new SolidBrush(Theme.SurfaceAlt);
        e.Graphics.FillRectangle(background, e.Bounds);

        var textBounds = Rectangle.Inflate(e.Bounds, -10, 0);
        TextRenderer.DrawText(
            e.Graphics, e.Header?.Text ?? string.Empty, Theme.FontSmall, textBounds, Theme.TextSecondary,
            TextFormatFlags.VerticalCenter | TextFormatFlags.Left | TextFormatFlags.NoPrefix);
    }

    private static void DrawSubItem(object? sender, DrawListViewSubItemEventArgs e)
    {
        bool selected = e.Item?.Selected == true;
        var rowColor = selected ? Theme.Accent : e.ItemIndex % 2 == 0 ? Theme.Surface : Theme.SurfaceAlt;

        using var background = new SolidBrush(rowColor);
        e.Graphics.FillRectangle(background, e.Bounds);

        string text = e.SubItem?.Text ?? string.Empty;
        var textColor = selected ? Theme.TextOnAccent : Theme.TextPrimary;

        if (!selected && e.ColumnIndex == 2 && text.Length > 0)
            textColor = Theme.StateActive;

        var textBounds = Rectangle.Inflate(e.Bounds, -10, 0);
        TextRenderer.DrawText(
            e.Graphics, text, Theme.FontBase, textBounds, textColor,
            TextFormatFlags.VerticalCenter | TextFormatFlags.Left | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);
    }

    private static void AdjustColumns(ListView listView)
    {
        if (listView.Columns.Count < 3)
            return;

        int available = listView.ClientSize.Width - listView.Columns[0].Width - listView.Columns[2].Width;
        listView.Columns[1].Width = Math.Max(120, available);
    }

    // ---- Lógica ----

    private void RefreshList()
    {
        // Conserva el snapshot de las ventanas que ya estaban en borderless
        // antes de este refresco: WindowEnumerator crea instancias nuevas de
        // ManagedWindow y perdería el estado original si no lo trasladamos.
        var previouslyModified = _windows.Where(w => w.IsBorderless).ToDictionary(w => w.Handle);

        _windows = WindowEnumerator.GetTopLevelWindows();
        foreach (var window in _windows)
        {
            if (previouslyModified.TryGetValue(window.Handle, out var previous))
                window.OriginalState = previous.OriginalState;
        }

        _listView.BeginUpdate();
        _listView.Items.Clear();
        foreach (var window in _windows)
        {
            var item = new ListViewItem(window.ProcessName);
            item.SubItems.Add(window.Title);
            item.SubItems.Add(window.IsBorderless ? "Borderless" : string.Empty);
            item.Tag = window;
            _listView.Items.Add(item);
        }
        _listView.EndUpdate();

        _statusLabel.Text = $"{_windows.Count} ventanas encontradas";
        UpdateButtonStates();
    }

    private ManagedWindow? GetSelectedWindow()
    {
        return _listView.SelectedItems.Count == 0
            ? null
            : (ManagedWindow)_listView.SelectedItems[0].Tag!;
    }

    private void UpdateButtonStates()
    {
        var window = GetSelectedWindow();
        _applyButton.Enabled = window is not null && !window.IsBorderless;
        _restoreButton.Enabled = window is not null && window.IsBorderless;
    }

    private void ApplyToSelected()
    {
        if (GetSelectedWindow() is not { } window)
            return;

        BorderlessWindowService.ApplyBorderless(window);
        _statusLabel.Text = $"Borderless aplicado a {window.ProcessName}";
        RefreshRow(window);
    }

    private void RestoreSelected()
    {
        if (GetSelectedWindow() is not { } window)
            return;

        BorderlessWindowService.Restore(window);
        _statusLabel.Text = $"Revertido: {window.ProcessName}";
        RefreshRow(window);
    }

    private void RefreshRow(ManagedWindow window)
    {
        foreach (ListViewItem item in _listView.Items)
        {
            if (ReferenceEquals(item.Tag, window))
            {
                item.SubItems[2].Text = window.IsBorderless ? "Borderless" : string.Empty;
                break;
            }
        }

        UpdateButtonStates();
    }
}
