using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using PCGuardian.Services;
using PCGuardian.Utils;

namespace PCGuardian.Forms
{
    public class MainForm : Form
    {
        private const string DeveloperName = "Denival Neto";
        private const string PixKey = "66981289787";

        private readonly Label cpuValueLabel;
        private readonly Label ramValueLabel;
        private readonly Label diskValueLabel;
        private readonly Label toolTitleLabel;
        private readonly Label toolSummaryLabel;
        private readonly Label toolWhenToUseLabel;
        private readonly Label toolTimeLabel;
        private readonly Label toolNoteLabel;
        private readonly Label lastActionLabel;
        private readonly Label statusLabel;
        private readonly ProgressBar progressBar;
        private readonly RichTextBox logOutput;
        private readonly TableLayoutPanel toolsListPanel;
        private readonly List<Button> actionButtons;
        private readonly Dictionary<MaintenanceToolDefinition, Panel> toolCards;
        private readonly List<MaintenanceToolDefinition> tools;
        private readonly SystemStatusMonitor statusMonitor;
        private Panel? detailsScrollPanel;

        private MaintenanceToolDefinition? selectedTool;

        public MainForm()
        {
            Text = "PC Guardian";
            AutoScaleMode = AutoScaleMode.Dpi;
            ClientSize = new Size(1480, 920);
            MinimumSize = new Size(1360, 860);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Color.FromArgb(9, 13, 24);
            ForeColor = Color.White;
            Font = new Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point);
            DoubleBuffered = true;

            actionButtons = new List<Button>();
            toolCards = new Dictionary<MaintenanceToolDefinition, Panel>();
            statusMonitor = new SystemStatusMonitor();
            Logger.Logged += OnLogReceived;

            cpuValueLabel = CreateMetricValueLabel();
            ramValueLabel = CreateMetricValueLabel();
            diskValueLabel = CreateMetricValueLabel();

            toolTitleLabel = CreateInfoValueLabel(new Font("Bahnschrift SemiBold", 20F, FontStyle.Regular, GraphicsUnit.Point), Color.White);
            toolSummaryLabel = CreateInfoValueLabel(new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point), Color.FromArgb(196, 208, 230));
            toolWhenToUseLabel = CreateInfoValueLabel(new Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point), Color.WhiteSmoke);
            toolTimeLabel = CreateInfoValueLabel(new Font("Segoe UI Semibold", 9.5F, FontStyle.Regular, GraphicsUnit.Point), Color.FromArgb(120, 210, 255));
            toolNoteLabel = CreateInfoValueLabel(new Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point), Color.FromArgb(210, 219, 235));
            lastActionLabel = CreateInfoValueLabel(new Font("Segoe UI Semibold", 9.5F, FontStyle.Regular, GraphicsUnit.Point), Color.FromArgb(140, 207, 168));

            statusLabel = new Label
            {
                Dock = DockStyle.Fill,
                Text = "Pronto para iniciar uma verificacao ou reparo.",
                ForeColor = Color.WhiteSmoke,
                TextAlign = ContentAlignment.MiddleLeft,
                Font = new Font("Segoe UI Semibold", 10F, FontStyle.Regular, GraphicsUnit.Point)
            };
            progressBar = new ProgressBar
            {
                Dock = DockStyle.Fill,
                Height = 22,
                Style = ProgressBarStyle.Blocks,
                MarqueeAnimationSpeed = 28
            };
            logOutput = new RichTextBox
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                BackColor = Color.FromArgb(11, 17, 31),
                ForeColor = Color.WhiteSmoke,
                BorderStyle = BorderStyle.None,
                Font = new Font("Consolas", 9.5F)
            };
            toolsListPanel = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                AutoScroll = true,
                BackColor = Color.Transparent,
                Padding = new Padding(0, 0, 8, 0)
            };
            toolsListPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));

            tools = CreateToolDefinitions();

            BuildLayout();
            PopulateToolCards();
            SelectTool(tools[0]);

            Load += MainForm_Load;
            FormClosing += MainForm_FormClosing;
        }

        private void MainForm_Load(object? sender, EventArgs e)
        {
            statusMonitor.StatusUpdated += UpdateSystemStatus;
            statusMonitor.Start();
            Logger.Log("PC Guardian iniciado.");
        }

        private void MainForm_FormClosing(object? sender, FormClosingEventArgs e)
        {
            statusMonitor.Dispose();
            Logger.Logged -= OnLogReceived;
        }

        private List<MaintenanceToolDefinition> CreateToolDefinitions()
        {
            return new List<MaintenanceToolDefinition>
            {
                new MaintenanceToolDefinition(
                    category: "COMPLETO",
                    title: "Fazer manutencao completa",
                    shortDescription: "Roda a sequencia principal para limpar, corrigir e verificar o computador.",
                    whenToUse: "Use quando o computador estiver muito ruim e voce quiser fazer uma revisao completa de uma vez.",
                    expectedTime: "15 a 45 min",
                    note: "Inclui limpeza, reparo do Windows, checagem de disco, rede, seguranca e salvamento do diagnostico.",
                    buttonText: "Rodar tudo",
                    accentColor: Color.FromArgb(255, 99, 132),
                    runningStatus: "Executando a manutencao completa...",
                    completedStatus: "Manutencao completa finalizada.",
                    executeAsync: RunFullMaintenanceAsync),

                new MaintenanceToolDefinition(
                    category: "SEGURANCA",
                    title: "Criar ponto de restauracao",
                    shortDescription: "Cria um ponto de seguranca antes de mexer nas correcoes mais fortes.",
                    whenToUse: "Use antes de rodar reparos mais pesados no Windows.",
                    expectedTime: "1 a 3 min",
                    note: "Pode falhar se a protecao do sistema estiver desativada no Windows.",
                    buttonText: "Criar",
                    accentColor: Color.FromArgb(140, 207, 168),
                    runningStatus: "Criando ponto de restauracao...",
                    completedStatus: "Ponto de restauracao criado.",
                    executeAsync: RestorePointService.RunAsync),

                new MaintenanceToolDefinition(
                    category: "LIMPEZA",
                    title: "Limpar arquivos temporarios",
                    shortDescription: "Remove lixo temporario do Windows para liberar espaco e aliviar o sistema.",
                    whenToUse: "Use quando o PC estiver cheio, lento ou acumulando muita sujeira temporaria.",
                    expectedTime: "2 a 5 min",
                    note: "Nao remove documentos pessoais. Tambem tenta esvaziar a Lixeira.",
                    buttonText: "Executar",
                    accentColor: Color.FromArgb(76, 201, 159),
                    runningStatus: "Limpando arquivos temporarios...",
                    completedStatus: "Limpeza de arquivos temporarios concluida.",
                    executeAsync: CleanupService.RunAsync),

                new MaintenanceToolDefinition(
                    category: "WINDOWS",
                    title: "Limpar sobras de atualizacoes do Windows",
                    shortDescription: "Remove componentes antigos do sistema que ficam sobrando depois das atualizacoes.",
                    whenToUse: "Use quando o Windows estiver ocupando muito espaco ou depois de muitas atualizacoes.",
                    expectedTime: "5 a 15 min",
                    note: "Ajuda a reduzir o peso do sistema, mas pode demorar dependendo do estado do Windows.",
                    buttonText: "Executar",
                    accentColor: Color.FromArgb(88, 166, 255),
                    runningStatus: "Limpando sobras de atualizacoes do Windows...",
                    completedStatus: "Limpeza das sobras do Windows concluida.",
                    executeAsync: ComponentCleanupService.RunAsync),

                new MaintenanceToolDefinition(
                    category: "ATUALIZACOES",
                    title: "Corrigir Windows Update",
                    shortDescription: "Reinicia os servicos de atualizacao e limpa o cache que pode travar os downloads.",
                    whenToUse: "Use quando o Windows nao consegue procurar, baixar ou instalar atualizacoes.",
                    expectedTime: "3 a 8 min",
                    note: "Depois do reparo, pode ser necessario procurar atualizacoes de novo.",
                    buttonText: "Executar",
                    accentColor: Color.FromArgb(255, 184, 77),
                    runningStatus: "Corrigindo o Windows Update...",
                    completedStatus: "Correcao do Windows Update concluida.",
                    executeAsync: WindowsUpdateRepairService.RunAsync),

                new MaintenanceToolDefinition(
                    category: "REPARO",
                    title: "Corrigir arquivos do Windows",
                    shortDescription: "Usa DISM e SFC para reparar arquivos do sistema que possam estar quebrados.",
                    whenToUse: "Use quando o Windows estiver com erros, travando ou se comportando de forma estranha.",
                    expectedTime: "10 a 30 min",
                    note: "Esta e uma das ferramentas mais importantes para corrigir problemas do sistema.",
                    buttonText: "Executar",
                    accentColor: Color.FromArgb(255, 128, 128),
                    runningStatus: "Corrigindo arquivos do Windows...",
                    completedStatus: "Correcao dos arquivos do Windows concluida.",
                    executeAsync: RepairService.RunAsync),

                new MaintenanceToolDefinition(
                    category: "DISCO",
                    title: "Verificar o disco",
                    shortDescription: "Faz uma checagem online do disco do sistema para buscar erros.",
                    whenToUse: "Use quando o computador estiver lento para abrir arquivos, travando ou dando erro de disco.",
                    expectedTime: "5 a 20 min",
                    note: "Se o Windows detectar problema serio, pode recomendar reiniciar para corrigir por completo.",
                    buttonText: "Executar",
                    accentColor: Color.FromArgb(245, 128, 128),
                    runningStatus: "Verificando o disco do sistema...",
                    completedStatus: "Verificacao do disco concluida.",
                    executeAsync: DiskCheckService.RunAsync),

                new MaintenanceToolDefinition(
                    category: "REDE",
                    title: "Corrigir internet e rede",
                    shortDescription: "Limpa o cache DNS e redefine a rede para corrigir falhas comuns de conexao.",
                    whenToUse: "Use quando a internet cair sem motivo, os sites nao abrirem ou o DNS parecer travado.",
                    expectedTime: "1 a 3 min",
                    note: "Pode ser necessario reiniciar o Windows para aplicar toda a correcao da rede.",
                    buttonText: "Executar",
                    accentColor: Color.FromArgb(56, 182, 255),
                    runningStatus: "Corrigindo internet e rede...",
                    completedStatus: "Correcao de internet e rede concluida.",
                    executeAsync: NetworkService.RunAsync),

                new MaintenanceToolDefinition(
                    category: "SEGURANCA",
                    title: "Checar seguranca do PC",
                    shortDescription: "Mostra se o Windows Defender, o firewall e o Secure Boot estao ativos.",
                    whenToUse: "Use para confirmar rapidamente se as protecoes basicas do computador estao ligadas.",
                    expectedTime: "Menos de 1 min",
                    note: "O resultado aparece na saida tecnica ao lado.",
                    buttonText: "Executar",
                    accentColor: Color.FromArgb(120, 210, 255),
                    runningStatus: "Checando a seguranca do PC...",
                    completedStatus: "Checagem de seguranca concluida.",
                    executeAsync: SecurityService.RunAsync),

                new MaintenanceToolDefinition(
                    category: "RELATORIO",
                    title: "Salvar relatorio do PC",
                    shortDescription: "Gera um arquivo com as informacoes principais do computador para consulta futura.",
                    whenToUse: "Use quando quiser guardar um resumo tecnico do equipamento depois da manutencao.",
                    expectedTime: "Menos de 1 min",
                    note: "O arquivo e salvo automaticamente na pasta Reports do aplicativo.",
                    buttonText: "Salvar",
                    accentColor: Color.FromArgb(180, 154, 255),
                    runningStatus: "Salvando relatorio do PC...",
                    completedStatus: "Relatorio do PC salvo.",
                    executeAsync: SystemReportService.RunAsync)
            };
        }

        private void BuildLayout()
        {
            var rootLayout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 3,
                BackColor = BackColor,
                Padding = new Padding(18)
            };
            rootLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 236F));
            rootLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            rootLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 118F));

            rootLayout.Controls.Add(CreateHeroPanel(), 0, 0);
            rootLayout.Controls.Add(CreateContentPanel(), 0, 1);
            rootLayout.Controls.Add(CreateFooterPanel(), 0, 2);

            Controls.Add(rootLayout);
        }

        private Control CreateHeroPanel()
        {
            var hero = new Panel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(28),
                Margin = new Padding(0, 0, 0, 14)
            };
            hero.Paint += (_, e) =>
            {
                var bounds = hero.ClientRectangle;
                using var brush = new LinearGradientBrush(
                    bounds,
                    Color.FromArgb(18, 35, 64),
                    Color.FromArgb(12, 111, 182),
                    LinearGradientMode.ForwardDiagonal);
                e.Graphics.FillRectangle(brush, bounds);
            };

            var heroLayout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                BackColor = Color.Transparent
            };
            heroLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 54F));
            heroLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 46F));

            var copyLayout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                RowCount = 4,
                BackColor = Color.Transparent
            };
            copyLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 24F));
            copyLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 58F));
            copyLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 46F));
            copyLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 28F));

            copyLayout.Controls.Add(new Label
            {
                Text = "PAINEL PARA LIMPAR, CORRIGIR E VERIFICAR O COMPUTADOR",
                ForeColor = Color.FromArgb(198, 226, 255),
                Font = new Font("Segoe UI Semibold", 8.5F, FontStyle.Regular, GraphicsUnit.Point),
                Dock = DockStyle.Fill
            }, 0, 0);

            copyLayout.Controls.Add(new Label
            {
                Text = "PC Guardian",
                ForeColor = Color.White,
                Font = new Font("Bahnschrift SemiBold", 30F, FontStyle.Regular, GraphicsUnit.Point),
                Dock = DockStyle.Fill
            }, 0, 1);

            copyLayout.Controls.Add(new Label
            {
                Text = "Escolha a ferramenta certa para limpar, corrigir ou verificar o computador sem confusao.",
                ForeColor = Color.FromArgb(228, 238, 255),
                Dock = DockStyle.Fill
            }, 0, 2);

            copyLayout.Controls.Add(new Label
            {
                Text = "Administrador | Ferramentas do Windows | Relatorio local",
                ForeColor = Color.FromArgb(198, 226, 255),
                Font = new Font("Segoe UI Semibold", 8.75F, FontStyle.Regular, GraphicsUnit.Point),
                Dock = DockStyle.Fill,
                AutoEllipsis = true,
                TextAlign = ContentAlignment.MiddleLeft
            }, 0, 3);

            var metricsPanel = new FlowLayoutPanel
            {
                Dock = DockStyle.Right,
                FlowDirection = FlowDirection.LeftToRight,
                AutoSize = true,
                WrapContents = false,
                BackColor = Color.Transparent,
                Padding = new Padding(0, 18, 0, 0),
                Margin = new Padding(0)
            };
            metricsPanel.Controls.Add(CreateMetricCard("Processador", cpuValueLabel));
            metricsPanel.Controls.Add(CreateMetricCard("Memoria RAM", ramValueLabel));
            metricsPanel.Controls.Add(CreateMetricCard("Disco", diskValueLabel));

            heroLayout.Controls.Add(copyLayout, 0, 0);
            heroLayout.Controls.Add(metricsPanel, 1, 0);
            hero.Controls.Add(heroLayout);
            return hero;
        }

        private Control CreateContentPanel()
        {
            var contentLayout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                BackColor = BackColor
            };
            contentLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 640F));
            contentLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));

            contentLayout.Controls.Add(CreateToolsPanel(), 0, 0);
            contentLayout.Controls.Add(CreateRightPanel(), 1, 0);
            return contentLayout;
        }

        private Control CreateToolsPanel()
        {
            var container = CreateCardPanel(new Padding(18));

            var layout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                RowCount = 2,
                BackColor = Color.Transparent
            };
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 72F));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            var header = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                RowCount = 2,
                BackColor = Color.Transparent
            };
            header.RowStyles.Add(new RowStyle(SizeType.Absolute, 34F));
            header.RowStyles.Add(new RowStyle(SizeType.Absolute, 28F));
            header.Controls.Add(new Label
            {
                Text = "Ferramentas para arrumar o PC",
                ForeColor = Color.White,
                Font = new Font("Bahnschrift SemiBold", 19F, FontStyle.Regular, GraphicsUnit.Point),
                Dock = DockStyle.Fill
            }, 0, 0);
            header.Controls.Add(new Label
            {
                Text = "Clique em uma opcao e veja do lado exatamente para que ela serve.",
                ForeColor = Color.FromArgb(165, 180, 205),
                Dock = DockStyle.Fill
            }, 0, 1);

            layout.Controls.Add(header, 0, 0);
            layout.Controls.Add(toolsListPanel, 0, 1);

            container.Controls.Add(layout);
            return container;
        }

        private Control CreateRightPanel()
        {
            var panel = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                RowCount = 2,
                Margin = new Padding(14, 0, 0, 0),
                BackColor = BackColor
            };
            panel.RowStyles.Add(new RowStyle(SizeType.Percent, 64F));
            panel.RowStyles.Add(new RowStyle(SizeType.Percent, 36F));

            panel.Controls.Add(CreateDetailsPanel(), 0, 0);
            panel.Controls.Add(CreateLogPanel(), 0, 1);
            return panel;
        }

        private Control CreateDetailsPanel()
        {
            var detailsCard = CreateCardPanel(new Padding(22, 20, 22, 20));
            detailsCard.AutoScroll = true;
            detailsScrollPanel = detailsCard;

            var layout = new TableLayoutPanel
            {
                Dock = DockStyle.Top,
                RowCount = 6,
                BackColor = Color.Transparent,
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink
            };
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 32F));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 48F));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 72F));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 72F));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 82F));
            layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));

            layout.Controls.Add(new Label
            {
                Text = "Detalhes da ferramenta",
                ForeColor = Color.White,
                Font = new Font("Bahnschrift SemiBold", 18F, FontStyle.Regular, GraphicsUnit.Point),
                Dock = DockStyle.Fill
            }, 0, 0);
            layout.Controls.Add(toolTitleLabel, 0, 1);
            layout.Controls.Add(CreateSectionBlock("O que esta ferramenta faz", toolSummaryLabel), 0, 2);
            layout.Controls.Add(CreateSectionBlock("Quando vale usar", toolWhenToUseLabel), 0, 3);
            layout.Controls.Add(CreateSectionBlock("Tempo medio e observacao", CreateTimeAndNotePanel()), 0, 4);
            layout.Controls.Add(CreateSectionBlock("Ultimo resultado", lastActionLabel), 0, 5);

            detailsCard.Controls.Add(layout);
            return detailsCard;
        }

        private Control CreateTimeAndNotePanel()
        {
            var panel = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                RowCount = 2,
                BackColor = Color.Transparent
            };
            panel.RowStyles.Add(new RowStyle(SizeType.Absolute, 24F));
            panel.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            panel.Controls.Add(toolTimeLabel, 0, 0);
            panel.Controls.Add(toolNoteLabel, 0, 1);
            return panel;
        }

        private Control CreateLogPanel()
        {
            var logCard = CreateCardPanel(new Padding(20));

            var layout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                RowCount = 2,
                BackColor = Color.Transparent
            };
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 34F));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            layout.Controls.Add(new Label
            {
                Text = "Saida tecnica",
                ForeColor = Color.White,
                Font = new Font("Bahnschrift SemiBold", 18F, FontStyle.Regular, GraphicsUnit.Point),
                Dock = DockStyle.Fill
            }, 0, 0);
            layout.Controls.Add(logOutput, 0, 1);

            logCard.Controls.Add(layout);
            return logCard;
        }

        private Control CreateFooterPanel()
        {
            var footer = CreateCardPanel(new Padding(18, 12, 18, 10));

            var layout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                RowCount = 3,
                BackColor = Color.Transparent
            };
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 22F));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 26F));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            layout.Controls.Add(statusLabel, 0, 0);
            layout.Controls.Add(progressBar, 0, 1);
            layout.Controls.Add(CreateFooterInfoPanel(), 0, 2);

            footer.Controls.Add(layout);
            return footer;
        }

        private void PopulateToolCards()
        {
            toolsListPanel.SuspendLayout();
            toolsListPanel.RowCount = 0;
            toolsListPanel.RowStyles.Clear();

            for (var i = 0; i < tools.Count; i++)
            {
                var tool = tools[i];
                var card = CreateToolCard(tool);
                toolCards[tool] = card;

                toolsListPanel.RowCount += 1;
                toolsListPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 172F));
                toolsListPanel.Controls.Add(card, 0, i);
            }

            toolsListPanel.ResumeLayout();
            RefreshToolSelectionStyles();
        }

        private Panel CreateToolCard(MaintenanceToolDefinition tool)
        {
            var card = new Panel
            {
                Dock = DockStyle.Fill,
                Margin = new Padding(0, 0, 0, 12),
                Padding = new Padding(20, 16, 20, 16),
                MinimumSize = new Size(0, 160),
                BackColor = Color.FromArgb(12, 18, 30)
            };

            card.Paint += (_, e) =>
            {
                var isSelected = ReferenceEquals(selectedTool, tool);
                using var accentBrush = new SolidBrush(tool.AccentColor);
                using var borderPen = new Pen(isSelected ? tool.AccentColor : Color.FromArgb(32, 43, 66), isSelected ? 2F : 1F);

                e.Graphics.FillRectangle(accentBrush, 0, 0, 6, card.Height);

                var rect = card.ClientRectangle;
                rect.Width -= 1;
                rect.Height -= 1;
                e.Graphics.DrawRectangle(borderPen, rect);
            };

            var layout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                BackColor = Color.Transparent
            };
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 152F));

            var textLayout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                RowCount = 4,
                BackColor = Color.Transparent
            };
            textLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 22F));
            textLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 38F));
            textLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 58F));
            textLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 24F));

            textLayout.Controls.Add(new Label
            {
                Text = tool.Category,
                ForeColor = tool.AccentColor,
                Font = new Font("Segoe UI Semibold", 8.5F, FontStyle.Regular, GraphicsUnit.Point),
                Dock = DockStyle.Fill
            }, 0, 0);

            textLayout.Controls.Add(new Label
            {
                Text = tool.Title,
                ForeColor = Color.White,
                Font = new Font("Segoe UI Semibold", 12F, FontStyle.Regular, GraphicsUnit.Point),
                Dock = DockStyle.Fill,
                AutoEllipsis = true
            }, 0, 1);

            textLayout.Controls.Add(new Label
            {
                Text = tool.ShortDescription,
                ForeColor = Color.FromArgb(173, 186, 208),
                Dock = DockStyle.Fill
            }, 0, 2);

            textLayout.Controls.Add(new Label
            {
                Text = $"Tempo medio: {tool.ExpectedTime}",
                ForeColor = Color.FromArgb(120, 210, 255),
                Dock = DockStyle.Fill
            }, 0, 3);

            var actionButton = CreateActionButton(tool.ButtonText, async (_, __) => await ExecuteToolAsync(tool));
            actionButtons.Add(actionButton);

            var buttonLayout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                RowCount = 3,
                BackColor = Color.Transparent
            };
            buttonLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            buttonLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));
            buttonLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            buttonLayout.Controls.Add(actionButton, 0, 1);

            layout.Controls.Add(textLayout, 0, 0);
            layout.Controls.Add(buttonLayout, 1, 0);
            card.Controls.Add(layout);

            AttachSelectionHandler(card, tool);
            return card;
        }

        private void AttachSelectionHandler(Control control, MaintenanceToolDefinition tool)
        {
            if (control is not Button)
            {
                control.Cursor = Cursors.Hand;
                control.Click += (_, __) => SelectTool(tool);
            }

            foreach (Control child in control.Controls)
            {
                AttachSelectionHandler(child, tool);
            }
        }

        private void SelectTool(MaintenanceToolDefinition tool)
        {
            selectedTool = tool;
            toolTitleLabel.Text = tool.Title;
            toolSummaryLabel.Text = tool.ShortDescription;
            toolWhenToUseLabel.Text = tool.WhenToUse;
            toolTimeLabel.Text = $"Tempo medio: {tool.ExpectedTime}";
            toolNoteLabel.Text = tool.Note;

            if (string.IsNullOrWhiteSpace(lastActionLabel.Text))
            {
                lastActionLabel.Text = "Nenhuma rotina foi executada ainda.";
            }

            RefreshToolSelectionStyles();
            ResetDetailsScroll();
        }

        private void RefreshToolSelectionStyles()
        {
            foreach (var pair in toolCards)
            {
                var isSelected = ReferenceEquals(selectedTool, pair.Key);
                pair.Value.BackColor = isSelected ? Color.FromArgb(17, 26, 43) : Color.FromArgb(12, 18, 30);
                pair.Value.Invalidate();
            }
        }

        private async Task ExecuteToolAsync(MaintenanceToolDefinition tool)
        {
            SelectTool(tool);
            SetActionButtonsEnabled(false);
            SetStatus(tool.RunningStatus);
            SetLastAction($"Em andamento: {tool.RunningStatus}");
            progressBar.Style = ProgressBarStyle.Marquee;

            try
            {
                await tool.ExecuteAsync(CancellationToken.None);
                SetStatus(tool.CompletedStatus);
                SetLastAction(tool.CompletedStatus);
            }
            catch (OperationCanceledException)
            {
                Logger.LogWarning("Operacao cancelada.");
                SetStatus("Operacao cancelada.");
                SetLastAction("A rotina foi cancelada antes de concluir.");
            }
            catch (Exception ex)
            {
                Logger.LogError(ex.Message);
                SetStatus("Erro durante a execucao.");
                SetLastAction("A rotina encontrou um erro. Veja a saida tecnica.");
            }
            finally
            {
                progressBar.Style = ProgressBarStyle.Blocks;
                progressBar.Value = 0;
                SetActionButtonsEnabled(true);
            }
        }

        private async Task RunFullMaintenanceAsync(CancellationToken cancellationToken)
        {
            var optionalWarning = false;

            SetLastAction("Tentando criar um ponto de restauracao antes da manutencao.");
            try
            {
                await RestorePointService.RunAsync(cancellationToken);
            }
            catch (Exception ex)
            {
                optionalWarning = true;
                Logger.LogWarning($"Nao foi possivel criar o ponto de restauracao: {ex.Message}");
            }

            SetStatus("Limpando arquivos temporarios...");
            await CleanupService.RunAsync(cancellationToken);

            SetStatus("Limpando sobras do Windows...");
            await ComponentCleanupService.RunAsync(cancellationToken);

            SetStatus("Corrigindo Windows Update...");
            await WindowsUpdateRepairService.RunAsync(cancellationToken);

            SetStatus("Corrigindo arquivos do Windows...");
            await RepairService.RunAsync(cancellationToken);

            SetStatus("Verificando o disco...");
            await DiskCheckService.RunAsync(cancellationToken);

            SetStatus("Corrigindo internet e rede...");
            await NetworkService.RunAsync(cancellationToken);

            SetStatus("Checando a seguranca do PC...");
            await SecurityService.RunAsync(cancellationToken);

            SetStatus("Salvando relatorio do PC...");
            try
            {
                await SystemReportService.RunAsync(cancellationToken);
            }
            catch (Exception ex)
            {
                optionalWarning = true;
                Logger.LogWarning($"Nao foi possivel salvar o relatorio final: {ex.Message}");
            }

            if (optionalWarning)
            {
                SetStatus("Manutencao principal concluida com avisos.");
                SetLastAction("As correcoes principais terminaram. Verifique os avisos na saida tecnica.");
            }
            else
            {
                SetStatus("Manutencao completa finalizada.");
                SetLastAction("Todas as etapas principais foram executadas com sucesso.");
            }
        }

        private void SetLastAction(string value)
        {
            if (lastActionLabel.InvokeRequired)
            {
                lastActionLabel.BeginInvoke(new Action(() => lastActionLabel.Text = value));
                return;
            }

            lastActionLabel.Text = value;
        }

        private void SetStatus(string value)
        {
            if (statusLabel.InvokeRequired)
            {
                statusLabel.BeginInvoke(new Action(() => statusLabel.Text = value));
                return;
            }

            statusLabel.Text = value;
        }

        private void SetActionButtonsEnabled(bool enabled)
        {
            foreach (var button in actionButtons)
            {
                button.Enabled = enabled;
            }
        }

        private void UpdateSystemStatus(int cpuPercent, int ramPercent, int diskPercent)
        {
            if (cpuValueLabel.InvokeRequired || ramValueLabel.InvokeRequired || diskValueLabel.InvokeRequired)
            {
                BeginInvoke(new Action(() => UpdateSystemStatus(cpuPercent, ramPercent, diskPercent)));
                return;
            }

            cpuValueLabel.Text = $"{cpuPercent}%";
            ramValueLabel.Text = $"{ramPercent}%";
            diskValueLabel.Text = $"{diskPercent}%";
        }

        private void OnLogReceived(object? sender, LogEventArgs e)
        {
            AppendLog(e.Message);
        }

        private void AppendLog(string message)
        {
            if (logOutput.InvokeRequired)
            {
                logOutput.BeginInvoke(new Action(() => AppendLog(message)));
                return;
            }

            logOutput.AppendText(message + Environment.NewLine);
            logOutput.SelectionStart = logOutput.TextLength;
            logOutput.ScrollToCaret();
        }

        private Panel CreateCardPanel(Padding padding)
        {
            var panel = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.FromArgb(16, 23, 38),
                Padding = padding
            };
            panel.Paint += (_, e) =>
            {
                using var borderPen = new Pen(Color.FromArgb(34, 45, 68));
                var rect = panel.ClientRectangle;
                rect.Width -= 1;
                rect.Height -= 1;
                e.Graphics.DrawRectangle(borderPen, rect);
            };
            return panel;
        }

        private Control CreateMetricCard(string title, Label valueLabel)
        {
            var panel = new Panel
            {
                Size = new Size(184, 94),
                BackColor = Color.FromArgb(18, 28, 48),
                Margin = new Padding(0, 0, 12, 0),
                Padding = new Padding(14, 12, 14, 10)
            };
            panel.Paint += (_, e) =>
            {
                using var borderPen = new Pen(Color.FromArgb(54, 79, 120));
                var rect = panel.ClientRectangle;
                rect.Width -= 1;
                rect.Height -= 1;
                e.Graphics.DrawRectangle(borderPen, rect);
            };

            var layout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                RowCount = 2,
                BackColor = Color.Transparent
            };
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 24F));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            layout.Controls.Add(new Label
            {
                Text = title,
                ForeColor = Color.FromArgb(180, 210, 245),
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI Semibold", 9F, FontStyle.Regular, GraphicsUnit.Point),
                AutoEllipsis = true
            }, 0, 0);

            valueLabel.Dock = DockStyle.Fill;
            layout.Controls.Add(valueLabel, 0, 1);

            panel.Controls.Add(layout);
            return panel;
        }

        private Control CreateFooterInfoPanel()
        {
            var panel = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                BackColor = Color.Transparent,
                Margin = new Padding(0, 4, 0, 0)
            };
            panel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            panel.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 116F));

            var infoLabel = new Label
            {
                Text = $"Desenvolvido por {DeveloperName} | PIX: {PixKey} | Dica: use \"Fazer manutencao completa\" para uma revisao geral.",
                ForeColor = Color.FromArgb(168, 187, 214),
                Font = new Font("Segoe UI", 8.75F, FontStyle.Regular, GraphicsUnit.Point),
                Dock = DockStyle.Fill,
                AutoEllipsis = true,
                TextAlign = ContentAlignment.MiddleLeft
            };

            var copyPixButton = CreateActionButton("Copiar PIX", (_, __) => CopyPixKey());
            copyPixButton.Size = new Size(104, 30);
            copyPixButton.Margin = new Padding(0);
            copyPixButton.Dock = DockStyle.Fill;

            var buttonPanel = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.Transparent,
                Padding = new Padding(12, 2, 0, 2)
            };
            buttonPanel.Controls.Add(copyPixButton);

            panel.Controls.Add(infoLabel, 0, 0);
            panel.Controls.Add(buttonPanel, 1, 0);

            return panel;
        }

        private Label CreateMetricValueLabel()
        {
            return new Label
            {
                Text = "--%",
                ForeColor = Color.White,
                Font = new Font("Bahnschrift SemiBold", 21F, FontStyle.Regular, GraphicsUnit.Point),
                TextAlign = ContentAlignment.MiddleLeft,
                AutoSize = false
            };
        }

        private Control CreateSectionBlock(string title, Control valueControl)
        {
            var panel = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                RowCount = 2,
                BackColor = Color.Transparent,
                Margin = new Padding(0)
            };
            panel.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            panel.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            panel.Controls.Add(new Label
            {
                Text = title.ToUpperInvariant(),
                ForeColor = Color.FromArgb(132, 150, 176),
                Font = new Font("Segoe UI Semibold", 8F, FontStyle.Regular, GraphicsUnit.Point),
                Dock = DockStyle.Fill
            }, 0, 0);
            panel.Controls.Add(valueControl, 0, 1);
            return panel;
        }

        private Label CreateInfoValueLabel(Font font, Color color)
        {
            return new Label
            {
                Dock = DockStyle.Fill,
                ForeColor = color,
                Font = font
            };
        }

        private Button CreateActionButton(string text, EventHandler clickHandler)
        {
            var button = new Button
            {
                Text = text,
                AutoSize = false,
                Size = new Size(118, 42),
                Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Regular, GraphicsUnit.Point),
                BackColor = Color.FromArgb(24, 104, 196),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand,
                TextAlign = ContentAlignment.MiddleCenter
            };
            button.FlatAppearance.BorderSize = 0;
            button.Click += clickHandler;
            return button;
        }

        private void ResetDetailsScroll()
        {
            if (detailsScrollPanel is null)
            {
                return;
            }

            if (detailsScrollPanel.InvokeRequired)
            {
                detailsScrollPanel.BeginInvoke(new Action(ResetDetailsScroll));
                return;
            }

            detailsScrollPanel.AutoScrollPosition = new Point(0, 0);
        }

        private void CopyPixKey()
        {
            try
            {
                Clipboard.SetText(PixKey);
                SetStatus("Chave PIX copiada.");
                SetLastAction($"Chave PIX copiada com sucesso: {PixKey}");
                Logger.Log($"Chave PIX copiada: {PixKey}");
            }
            catch (Exception ex)
            {
                Logger.LogError($"Nao foi possivel copiar a chave PIX: {ex.Message}");
                SetStatus("Nao foi possivel copiar a chave PIX.");
                SetLastAction("Copie manualmente a chave PIX mostrada no rodape.");
            }
        }

        private sealed class MaintenanceToolDefinition
        {
            public MaintenanceToolDefinition(
                string category,
                string title,
                string shortDescription,
                string whenToUse,
                string expectedTime,
                string note,
                string buttonText,
                Color accentColor,
                string runningStatus,
                string completedStatus,
                Func<CancellationToken, Task> executeAsync)
            {
                Category = category;
                Title = title;
                ShortDescription = shortDescription;
                WhenToUse = whenToUse;
                ExpectedTime = expectedTime;
                Note = note;
                ButtonText = buttonText;
                AccentColor = accentColor;
                RunningStatus = runningStatus;
                CompletedStatus = completedStatus;
                ExecuteAsync = executeAsync;
            }

            public string Category { get; }
            public string Title { get; }
            public string ShortDescription { get; }
            public string WhenToUse { get; }
            public string ExpectedTime { get; }
            public string Note { get; }
            public string ButtonText { get; }
            public Color AccentColor { get; }
            public string RunningStatus { get; }
            public string CompletedStatus { get; }
            public Func<CancellationToken, Task> ExecuteAsync { get; }
        }
    }
}
