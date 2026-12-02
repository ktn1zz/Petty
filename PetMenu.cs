using System.Diagnostics;
using System.Drawing.Drawing2D;

sealed class PetMenu : Form
{
    private const int PanelWidth = 350;
    private const int PanelHeight = 413;

    private static readonly Color Surface = Color.FromArgb(25, 26, 28);
    private static readonly Color Raised = Color.FromArgb(34, 35, 38);
    private static readonly Color Hover = Color.FromArgb(45, 47, 50);
    private static readonly Color Selected = Color.FromArgb(56, 58, 61);
    private static readonly Color Border = Color.FromArgb(59, 61, 64);
    private static readonly Color TextColor = Color.FromArgb(240, 240, 241);
    private static readonly Color Secondary = Color.FromArgb(176, 178, 182);
    private static readonly Color FocusColor = Color.FromArgb(187, 190, 195);

    private readonly PetWindow pet;
    private readonly Font regularFont = new("Segoe UI", 9.5f);
    private readonly Font titleFont = new("Segoe UI", 15f, FontStyle.Bold);
    private readonly Font iconFont = new("Segoe UI Symbol", 13f);
    private readonly Label title = new() { Text = "Petty" };
    private readonly Label actionsLabel = new() { Text = "Actions" };
    private readonly Label sizeLabel = new() { Text = "Size" };
    private readonly Panel sizePicker = new() { TabIndex = 7 };
    private readonly Panel gallery = new() { TabIndex = 2, Visible = false, BackColor = Surface };
    private readonly System.Windows.Forms.Timer previewTimer = new() { Interval = 90 };
    private readonly Stopwatch previewClock = new();
    private readonly CheckBox startup = new()
    {
        AccessibleName = "Start with Windows",
        Text = "Start with Windows",
        TabIndex = 8,
        AutoCheck = false,
        FlatStyle = FlatStyle.Flat,
    };
    private readonly Button closeButton;
    private readonly Button chooseButton;
    private readonly Button specialButton;
    private readonly Button quitButton;
    private readonly Button[] actions;
    private readonly RadioButton[] sizes;
    private readonly Button[] petOptions;
    private readonly Control[] currentPetControls;
    private Button? previewButton;
    private bool choosing;
    private float scale;
    private Rectangle lastPetBounds;

    public PetMenu(PetWindow pet)
    {
        this.pet = pet;
        Text = "Petty controls";
        FormBorderStyle = FormBorderStyle.None;
        StartPosition = FormStartPosition.Manual;
        AutoScaleMode = AutoScaleMode.None;
        ShowInTaskbar = false;
        TopMost = true;
        DoubleBuffered = true;
        BackColor = Surface;
        ForeColor = TextColor;
        Font = regularFont;

        title.Font = titleFont;
        title.TextAlign = ContentAlignment.MiddleLeft;
        actionsLabel.ForeColor = Secondary;
        sizeLabel.ForeColor = Secondary;
        actionsLabel.TextAlign = ContentAlignment.MiddleLeft;
        sizeLabel.TextAlign = ContentAlignment.MiddleLeft;

        closeButton = CreateButton("Close menu", "×", 0, Hide, quiet: true);
        chooseButton = CreateButton("Choose pet", "", 1, ToggleGallery);
        actions =
        [
            CreateButton("Pet", "♡", 2, () => Play(PetActivity.Petted)),
            CreateButton("Stretch", "↗", 3, () => Play(PetActivity.Stretching)),
            CreateButton("Nap", "☾", 4, () => Play(PetActivity.Sleeping)),
            CreateButton("Groom", "✧", 5, () => Play(PetActivity.Grooming)),
        ];
        specialButton = CreateButton(pet.SelectedPet.SpecialAction, "◇", 6, () => Play(PetActivity.Special));

        sizes = new[] { "Small", "Medium", "Large" }.Select((name, index) =>
        {
            var option = new RadioButton
            {
                Text = name,
                Appearance = Appearance.Button,
                FlatStyle = FlatStyle.Flat,
                TabIndex = index,
                Cursor = Cursors.Hand,
            };
            option.CheckedChanged += (_, _) =>
            {
                if (option.Checked)
                {
                    pet.PetSize = index + 1;
                }

                option.Invalidate();
            };
            option.Paint += (_, e) => PaintSizeOption(option, e.Graphics);
            sizePicker.Controls.Add(option);
            return option;
        }).ToArray();

        startup.Cursor = Cursors.Hand;
        startup.Paint += (_, e) => PaintStartup(e.Graphics);
        startup.Click += (_, _) =>
        {
            if (pet.SetStartup(!startup.Checked))
            {
                RefreshStartup();
            }
            else
            {
                startup.Text = "Couldn't change Windows startup";
            }
        };

        quitButton = CreateButton("Quit Petty", "", 9, () =>
        {
            Hide();
            pet.Close();
        }, quiet: true);
        petOptions = PetCatalog.All.Select(CreatePetOption).ToArray();
        gallery.Controls.AddRange(petOptions);
        previewTimer.Tick += (_, _) => UpdatePreview();
        currentPetControls = [actionsLabel, sizeLabel, sizePicker, startup, quitButton, specialButton, .. actions];
        Controls.AddRange([title, closeButton, chooseButton, gallery, .. currentPetControls]);
    }

    public void ShowForPet()
    {
        PlaceByPet(pet.Bounds);
        if (!Visible)
        {
            ShowGallery(false);
        }

        sizes[pet.PetSize - 1].Checked = true;
        RefreshStartup();

        if (!Visible)
        {
            Show(pet);
        }

        Activate();
    }

    public void FollowPet()
    {
        if (!Visible || lastPetBounds == pet.Bounds || closeButton.Capture || chooseButton.Capture ||
            quitButton.Capture || specialButton.Capture || startup.Capture ||
            actions.Any(button => button.Capture) || sizes.Any(option => option.Capture) ||
            petOptions.Any(option => option.Capture))
        {
            return;
        }

        PlaceByPet(pet.Bounds);
    }

    private void PlaceByPet(Rectangle petBounds)
    {
        Rectangle area = Screen.FromRectangle(petBounds).WorkingArea;
        float dpiScale = pet.DeviceDpi / 96f;
        float fit = Math.Min((area.Width - 2f) / PanelWidth, (area.Height - 2f) / PanelHeight);
        float nextScale = Math.Min(dpiScale, Math.Max(.05f, fit));
        if (nextScale != scale)
        {
            LayoutAt(nextScale);
        }

        int x = Math.Clamp(petBounds.Left + (petBounds.Width - Width) / 2,
            area.Left, Math.Max(area.Left, area.Right - Width));
        int margin = Pixels(8);
        int above = petBounds.Top - Height - margin;
        int below = petBounds.Bottom + margin;
        int y = above < area.Top && below + Height <= area.Bottom ? below : above;
        y = Math.Clamp(y, area.Top, Math.Max(area.Top, area.Bottom - Height));

        Point nextLocation = new(x, y);
        if (nextLocation != Location)
        {
            Location = nextLocation;
        }

        lastPetBounds = petBounds;
    }

    protected override void OnVisibleChanged(EventArgs e)
    {
        base.OnVisibleChanged(e);
        if (!Visible)
        {
            previewTimer.Stop();
        }
    }

    protected override void OnDeactivate(EventArgs e)
    {
        base.OnDeactivate(e);
        Hide();
    }

    protected override void OnFormClosing(FormClosingEventArgs e)
    {
        base.OnFormClosing(e);
        if (e.CloseReason == CloseReason.UserClosing)
        {
            e.Cancel = true;
            Hide();
        }
    }

    protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
    {
        if (keyData == Keys.Escape)
        {
            if (choosing)
            {
                ShowGallery(false);
            }
            else
            {
                Hide();
            }

            return true;
        }

        return base.ProcessCmdKey(ref msg, keyData);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        Graphics graphics = e.Graphics;
        graphics.SmoothingMode = SmoothingMode.AntiAlias;

        using var border = new Pen(Border);
        using var outline = Rounded(new Rectangle(0, 0, Width - 1, Height - 1), Pixels(13));
        graphics.DrawPath(border, outline);
        graphics.DrawLine(border, Pixels(16), Pixels(73), Width - Pixels(16), Pixels(73));
        if (!choosing)
        {
            graphics.DrawLine(border, Pixels(16), Pixels(332), Width - Pixels(16), Pixels(332));
            graphics.DrawLine(border, Pixels(16), Pixels(376), Width - Pixels(16), Pixels(376));
        }

        Rectangle tile = new(Pixels(16), Pixels(15), Pixels(50), Pixels(46));
        DrawSurface(graphics, tile, Pixels(9), Raised, Border);

        int pixelSize = Math.Max(1, Pixels(2));
        DrawSprite(graphics, pet.SelectedPet, PetActivity.Sitting, 0,
            tile.Left + (tile.Width - PetArt.Width * pixelSize) / 2,
            tile.Bottom - (PetArt.Height + 2) * pixelSize, pixelSize);
    }

    protected override void Dispose(bool disposing)
    {
        base.Dispose(disposing);
        if (disposing)
        {
            previewTimer.Dispose();
            regularFont.Dispose();
            titleFont.Dispose();
            iconFont.Dispose();
        }
    }

    private Button CreateButton(string label, string glyph, int tabIndex, Action invoke, bool quiet = false)
    {
        var button = new Button
        {
            Text = label,
            FlatStyle = FlatStyle.Flat,
            UseVisualStyleBackColor = false,
            TabIndex = tabIndex,
            Cursor = Cursors.Hand,
        };
        button.Click += (_, _) => invoke();
        button.Paint += (_, e) =>
        {
            bool iconOnly = label == "Close menu";
            bool hovered = IsHovered(button);

            PaintButtonBase(e.Graphics, button, hovered ? Hover : quiet ? Surface : Raised,
                button.Focused ? FocusColor : quiet ? null : Border);

            int inset = Pixels(11);
            if (glyph.Length > 0)
            {
                Rectangle icon = iconOnly
                    ? button.ClientRectangle
                    : new Rectangle(inset, 0, Pixels(22), button.Height);
                DrawText(e.Graphics, glyph, iconFont, icon, Secondary, centered: true);
                inset += Pixels(30);
            }

            if (!iconOnly)
            {
                Rectangle text = new(inset, 0, Math.Max(0, button.Width - inset - Pixels(6)), button.Height);
                DrawText(e.Graphics, button.Text, regularFont, text, quiet ? Secondary : TextColor);
            }
        };
        return button;
    }

    private void ToggleGallery() => ShowGallery(!choosing);

    private void ShowGallery(bool open)
    {
        choosing = open;
        title.Text = open ? "Pets" : pet.SelectedPet.Name;
        chooseButton.Text = open ? "Back" : "Choose pet";
        specialButton.Text = pet.SelectedPet.SpecialAction;

        foreach (Control control in currentPetControls)
        {
            control.Visible = !open;
        }

        gallery.Visible = open;
        previewButton = open ? SelectedPetOption() : null;
        if (open)
        {
            previewClock.Restart();
            previewTimer.Start();
        }
        else
        {
            previewTimer.Stop();
            if (ContainsFocus)
            {
                ActiveControl = chooseButton;
            }
        }

        Invalidate();
    }

    private Button CreatePetOption(PetDefinition definition, int index)
    {
        var option = new Button
        {
            Text = definition.Name,
            Tag = definition,
            FlatStyle = FlatStyle.Flat,
            UseVisualStyleBackColor = false,
            TabIndex = index,
            Cursor = Cursors.Hand,
        };
        option.Click += (_, _) =>
        {
            pet.SelectPet(definition);
            ShowGallery(false);
        };
        option.Paint += (_, e) =>
        {
            bool selected = definition == pet.SelectedPet;
            Color fill = selected ? Selected : IsHovered(option) ? Hover : Raised;
            PaintButtonBase(e.Graphics, option, fill, option.Focused ? FocusColor : Border);

            int pixelSize = Math.Max(1, Pixels(2));
            PetActivity activity = option == previewButton ? PetActivity.Walking : PetActivity.Sitting;
            int frame = definition.FrameAt(activity, previewClock.Elapsed.TotalSeconds);
            DrawSprite(e.Graphics, definition, activity, frame, Pixels(7),
                option.Height - Pixels(6) - PetArt.Height * pixelSize, pixelSize);
            Rectangle text = new(Pixels(64), 0, Math.Max(0, option.Width - Pixels(71)), option.Height);
            DrawText(e.Graphics, option.Text, regularFont, text, TextColor);
        };
        return option;
    }

    private Button? SelectedPetOption() =>
        petOptions.FirstOrDefault(button => ReferenceEquals(button.Tag, pet.SelectedPet));

    private void UpdatePreview()
    {
        Button? next = petOptions.FirstOrDefault(IsHovered) ?? petOptions.FirstOrDefault(button => button.Focused) ??
            SelectedPetOption();
        if (previewButton != next)
        {
            previewButton?.Invalidate();
            previewButton = next;
        }

        previewButton?.Invalidate();
    }

    private static void DrawSprite(Graphics graphics, PetDefinition definition, PetActivity activity, int frame,
        int x, int y, int scale)
    {
        GraphicsState state = graphics.Save();
        graphics.SmoothingMode = SmoothingMode.None;
        graphics.TranslateTransform(x, y);
        definition.Draw(graphics, activity, frame, 1, scale);
        graphics.Restore(state);
    }

    private void PaintSizeOption(RadioButton option, Graphics graphics)
    {
        graphics.SmoothingMode = SmoothingMode.AntiAlias;
        graphics.Clear(Raised);
        Rectangle shape = new(0, 0, option.Width - 1, option.Height - 1);
        Color fill = option.Checked ? Selected : IsHovered(option) ? Hover : Raised;
        DrawSurface(graphics, shape, Pixels(6), fill, option.Focused ? FocusColor : null);
        DrawText(graphics, option.Text, regularFont, option.ClientRectangle,
            option.Checked ? TextColor : Secondary, centered: true);
    }

    private void PaintStartup(Graphics graphics)
    {
        PaintButtonBase(graphics, startup, startup.Enabled && IsHovered(startup) ? Hover : Surface,
            startup.Focused ? FocusColor : null);
        Rectangle text = new(Pixels(10), 0, Math.Max(0, startup.Width - Pixels(65)), startup.Height);
        DrawText(graphics, startup.Text, regularFont, text, startup.Enabled ? TextColor : Secondary);

        Rectangle track = new(startup.Width - Pixels(44), (startup.Height - Pixels(18)) / 2, Pixels(34), Pixels(18));
        DrawSurface(graphics, track, Pixels(9), startup.Checked ? FocusColor : Raised, Border);
        int dotSize = Pixels(10);
        int x = startup.Checked ? track.Right - dotSize - Pixels(4) : track.Left + Pixels(4);
        using var dot = new SolidBrush(startup.Checked ? Surface : Secondary);
        graphics.FillEllipse(dot, x, track.Top + (track.Height - dotSize) / 2, dotSize, dotSize);
    }

    private void PaintButtonBase(Graphics graphics, Control control, Color fill, Color? stroke)
    {
        graphics.SmoothingMode = SmoothingMode.AntiAlias;
        graphics.Clear(Surface);
        DrawSurface(graphics, new Rectangle(0, 0, control.Width - 1, control.Height - 1), Pixels(8), fill, stroke);
    }

    private void LayoutAt(float nextScale)
    {
        scale = nextScale;
        ClientSize = new Size(Pixels(PanelWidth), Pixels(PanelHeight));
        using var shape = Rounded(ClientRectangle, Pixels(13));
        Region = new Region(shape);

        Place(title, 79, 15, 128, 46);
        Place(chooseButton, 209, 21, 84, 32);
        Place(closeButton, 300, 21, 33, 32);
        Place(actionsLabel, 16, 86, 318, 18);
        for (int index = 0; index < actions.Length; index++)
        {
            Place(actions[index], 16 + index % 2 * 163, 109 + index / 2 * 47, 155, 40);
        }

        Place(specialButton, 16, 203, 318, 36);
        Place(sizeLabel, 16, 252, 318, 18);
        Place(sizePicker, 16, 278, 318, 38);
        sizePicker.BackColor = Raised;
        using var sizeShape = Rounded(sizePicker.ClientRectangle, Pixels(8));
        sizePicker.Region = new Region(sizeShape);
        for (int index = 0; index < sizes.Length; index++)
        {
            Place(sizes[index], 3 + index * 104, 3, 104, 32);
        }

        Place(startup, 16, 337, 318, 34);
        Place(quitButton, 16, 380, 318, 27);
        Place(gallery, 16, 86, 318, 309);
        for (int index = 0; index < petOptions.Length; index++)
        {
            Place(petOptions[index], index % 2 * 163, index / 2 * 63, 155, 55);
        }
    }

    private void Play(PetActivity activity)
    {
        Hide();
        pet.PlayMenuAction(activity);
    }

    private void RefreshStartup()
    {
        bool? enabled = pet.ReadStartup();
        startup.Enabled = enabled.HasValue;
        startup.Checked = enabled == true;
        startup.Text = enabled.HasValue ? "Start with Windows" : "Windows startup unavailable";
    }

    private static bool IsHovered(Control control) =>
        control.ClientRectangle.Contains(control.PointToClient(Cursor.Position));

    private int Pixels(int value) => (int)Math.Round(value * scale);

    private void Place(Control control, int x, int y, int width, int height) =>
        control.SetBounds(Pixels(x), Pixels(y), Pixels(x + width) - Pixels(x), Pixels(y + height) - Pixels(y));

    private static void DrawText(Graphics graphics, string text, Font font, Rectangle bounds, Color color,
        bool centered = false)
    {
        TextFormatFlags flags = TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine |
            TextFormatFlags.NoPadding | TextFormatFlags.NoPrefix | TextFormatFlags.EndEllipsis;
        if (centered)
        {
            flags |= TextFormatFlags.HorizontalCenter;
        }

        TextRenderer.DrawText(graphics, text, font, bounds, color, flags);
    }

    private static void DrawSurface(Graphics graphics, Rectangle bounds, int radius, Color fill, Color? stroke)
    {
        using var shape = Rounded(bounds, radius);
        using var brush = new SolidBrush(fill);
        graphics.FillPath(brush, shape);
        if (stroke.HasValue)
        {
            using var pen = new Pen(stroke.Value);
            graphics.DrawPath(pen, shape);
        }
    }

    private static GraphicsPath Rounded(Rectangle bounds, int radius)
    {
        var path = new GraphicsPath();
        int diameter = Math.Min(radius * 2, Math.Min(bounds.Width, bounds.Height));
        if (diameter <= 0)
        {
            path.AddRectangle(bounds);
            return path;
        }

        path.AddArc(bounds.Left, bounds.Top, diameter, diameter, 180, 90);
        path.AddArc(bounds.Right - diameter, bounds.Top, diameter, diameter, 270, 90);
        path.AddArc(bounds.Right - diameter, bounds.Bottom - diameter, diameter, diameter, 0, 90);
        path.AddArc(bounds.Left, bounds.Bottom - diameter, diameter, diameter, 90, 90);
        path.CloseFigure();
        return path;
    }
}
