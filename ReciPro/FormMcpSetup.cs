using ReciPro.Mcp.Setup;
using System.Diagnostics;
using System.IO;
using System.Windows.Forms;

namespace ReciPro;

// 261213Ch 追加。コンストラクターでは設定を探索しない (診断・画面の撮影でも呼ばれる)。
public partial class FormMcpSetup : Form
{
    private SetupPlan pending;
    private readonly string registerText, instructions;
    private readonly string exe = string.Equals(Path.GetFileName(Environment.ProcessPath), "dotnet.exe", StringComparison.OrdinalIgnoreCase)
        ? Path.Combine(AppContext.BaseDirectory, "ReciPro.exe") : Environment.ProcessPath;

    // 261213Ch 追加
    public FormMcpSetup()
    {
        InitializeComponent();
        registerText = add0.Text;
        instructions = preview.Text;
    }

    // 261213Ch 追加
    internal void RefreshClients()
    {
        pending = null;
        apply.Enabled = false;
        preview.Text = instructions;
        notice.Text = "";
        Label[] states = [status0, status1, status2];
        Button[] actions = [add0, add1, add2], removals = [remove0, remove1, remove2];
        for (int i = 0; i < states.Length; i++)
        {
            var plan = McpSetup.Plan((Client)i, exe);
            states[i].Text = Status(plan.State);
            actions[i].Text = plan.State == SetupState.Update ? UpdateText : registerText;
            actions[i].Tag = plan.State;
            actions[i].Enabled = plan.CanRegister && plan.State is SetupState.Add or SetupState.Update;
            removals[i].Enabled = plan.CanRemove;
            if (plan.Current != null && !plan.CanRemove)
                preview.AppendText("\r\n" + ClientName(plan.Client) + " — " + ExtraSettings);
            if (plan.FileName != null && !plan.CanRegister)
                notice.Text = Localization.Loc(
                    en: "Extract the full package to a permanent folder and reopen ReciPro.", ja: "一時フォルダー以外にすべて展開し、ReciPro を開き直してください。",
                    de: "Alles in einen dauerhaften Ordner entpacken und ReciPro erneut öffnen.", fr: "Extrayez tout dans un dossier permanent et relancez ReciPro.",
                    es: "Extraiga todo en una carpeta permanente y vuelva a abrir ReciPro.", pt: "Extraia tudo em uma pasta permanente e reabra o ReciPro.",
                    it: "Estrai tutto in una cartella permanente e riapri ReciPro.", ru: "Распакуйте всё в постоянную папку и снова откройте ReciPro.",
                    zhHans: "请完整解压到非临时文件夹并重新打开 ReciPro。", zhHant: "請完整解壓縮至非暫存資料夾並重新開啟 ReciPro。",
                    ko: "임시 폴더가 아닌 곳에 모두 압축 해제한 후 ReciPro를 다시 여세요.");
        }
        // 261217Cl 変更前: 判定を FormMain.IsPortable に一本化し、OneDrive の案内の一文を足した
        //if (notice.Text.Length == 0 && File.Exists(Path.Combine(AppContext.BaseDirectory, "README-PORTABLE.txt")))
        //    notice.Text = Localization.Loc(
        //        en: "If you move this folder, update the registration.", ja: "このフォルダーを移動したら登録を更新してください。",
        //        de: "Nach einem Ordnerwechsel die Registrierung aktualisieren.", fr: "Si vous déplacez ce dossier, mettez à jour l’enregistrement.",
        //        es: "Si mueve esta carpeta, actualice el registro.", pt: "Se mover esta pasta, atualize o registro.",
        //        it: "Se sposti questa cartella, aggiorna la registrazione.", ru: "После перемещения папки обновите регистрацию.",
        //        zhHans: "移动此文件夹后请更新注册。", zhHant: "移動此資料夾後請更新註冊。",
        //        ko: "폴더를 옮기면 등록을 업데이트하세요.");
        // 261217Cl 変更: ポータブル版だけ、OneDrive の中に置いたときの案内も出す。オンラインのみにされた AMCSD.cdb4 は、
        // 在ることの確認は通るのに、MCP の最初の結晶の検索で取得待ち・失敗になりうるため (codex2 査読 261217 の任意 4、作者「ポータブル版にだけ」)
        if (notice.Text.Length == 0 && FormMain.IsPortable)
            notice.Text = Localization.Loc(
                en: "If you move this folder, update the registration.\r\nIn OneDrive, choose “Always keep on this device” for this folder.",
                ja: "このフォルダーを移動したら登録を更新してください。\r\nOneDrive の中に置くときは、このフォルダーを「このデバイス上で常に保持する」にしてください。",
                de: "Nach einem Ordnerwechsel die Registrierung aktualisieren.\r\nIn OneDrive für diesen Ordner „Immer auf diesem Gerät beibehalten“ wählen.",
                fr: "Si vous déplacez ce dossier, mettez à jour l’enregistrement.\r\nDans OneDrive, choisissez « Toujours conserver sur cet appareil » pour ce dossier.",
                es: "Si mueve esta carpeta, actualice el registro.\r\nEn OneDrive, elija «Mantenerlo siempre en este dispositivo» para esta carpeta.",
                pt: "Se mover esta pasta, atualize o registro.\r\nNo OneDrive, escolha “Sempre manter neste dispositivo” para esta pasta.",
                it: "Se sposti questa cartella, aggiorna la registrazione.\r\nIn OneDrive, scegli «Conserva sempre su questo dispositivo» per questa cartella.",
                ru: "После перемещения папки обновите регистрацию.\r\nВ OneDrive выберите для этой папки «Всегда сохранять на этом устройстве».",
                zhHans: "移动此文件夹后请更新注册。\r\n若放在 OneDrive 中，请将此文件夹设为“始终保留在此设备上”。",
                zhHant: "移動此資料夾後請更新註冊。\r\n若放在 OneDrive 中，請將此資料夾設為「永遠保留在此裝置上」。",
                ko: "폴더를 옮기면 등록을 업데이트하세요.\r\nOneDrive에 두는 경우 이 폴더를 '항상 이 장치에 유지'로 설정하세요.");
    }

    // 261213Ch 追加。変更前の実行パス以外の既存値を表示しない。
    private void Preview_Click(object sender, EventArgs e)
    {
        var client = sender == add0 || sender == remove0 ? Client.ClaudeCode :
            sender == add1 || sender == remove1 ? Client.Codex : Client.Desktop;
        bool remove = sender == remove0 || sender == remove1 || sender == remove2;
        var plan = McpSetup.Plan(client, exe, remove);
        if (plan.Proposed == null || plan.Proposed == plan.Original ||
            (!remove && !Equals(((Button)sender).Tag, plan.State)))
        {
            RefreshClients();
            notice.Text = Failed;
            return;
        }
        pending = plan;
        string name = ClientName(client);
        // 261217Cl 変更: パスと変更の行の間の空行を省く (窓を詰めたので、変更の行が欄の下で切れないように)
        //preview.Text = $"{name}    ·    recipro    ·    {((Button)sender).Text}\r\n{plan.FileName}\r\n\r\n" +
        preview.Text = $"{name}    ·    recipro    ·    {((Button)sender).Text}\r\n{plan.FileName}\r\n" +
            (plan.Current != null ? $"−   \"{plan.Current}\" --mcp\r\n" : "") +
            (plan.Exe != null ? $"+   \"{plan.Exe}\" --mcp" : "");
        if (plan.Current != null && !plan.CanRemove)
            preview.AppendText("\r\n" + ExtraSettings);
        preview.Select(0, 0);
        preview.ScrollToCaret();
        notice.Text = string.Format(Localization.Loc(
            en: "Quit {0} before applying. A backup will be made.", ja: "{0} を終了してから適用してください。変更前の控えを作ります。",
            de: "Beenden Sie {0} vor dem Anwenden. Eine Sicherung wird erstellt.", fr: "Quittez {0} avant d’appliquer. Une sauvegarde sera créée.",
            es: "Cierre {0} antes de aplicar. Se creará una copia de seguridad.", pt: "Feche o {0} antes de aplicar. Será feito um backup.",
            it: "Chiudi {0} prima di applicare. Verrà creato un backup.", ru: "Закройте {0} перед применением. Будет создана резервная копия.",
            zhHans: "请先退出 {0} 再应用。将创建备份。", zhHant: "請先結束 {0} 再套用。將建立備份。",
            ko: "{0}을(를) 종료한 후 적용하세요. 백업이 생성됩니다."), name);
        apply.Enabled = true;
    }

    // 261213Ch 追加
    private void Apply_Click(object sender, EventArgs e)
    {
        if (pending == null) return;
        string name = ClientName(pending.Client);
        bool saved = McpSetup.Apply(pending, out var backup);
        RefreshClients();
        if (saved)
            notice.Text = string.Format(Localization.Loc(
                en: "Saved. Restart {0}.", ja: "保存しました。{0} を再起動してください。",
                de: "Gespeichert. Starten Sie {0} neu.", fr: "Enregistré. Redémarrez {0}.",
                es: "Guardado. Reinicie {0}.", pt: "Salvo. Reinicie o {0}.",
                it: "Salvato. Riavvia {0}.", ru: "Сохранено. Перезапустите {0}.",
                zhHans: "已保存。请重新启动 {0}。", zhHant: "已儲存。請重新啟動 {0}。",
                ko: "저장했습니다. {0}을(를) 다시 시작하세요."), name);
        else if (backup == null) notice.Text = Failed;
        else
        {
            // 261213Ch 置換後の照合失敗では再試行を勧めず、控えの場所を明示する。
            notice.Text = "";
            preview.Text = Localization.Loc(
                en: "Could not verify the saved settings. Check the backup at", ja: "保存結果を確認できません。控えを確認してください。",
                de: "Gespeicherte Einstellungen nicht verifiziert. Prüfen Sie die Sicherungskopie.",
                fr: "Impossible de vérifier les paramètres enregistrés. Vérifiez la sauvegarde.",
                es: "No se pudo verificar la configuración guardada. Revise la copia de seguridad.",
                pt: "Não foi possível verificar as configurações salvas. Confira o backup.",
                it: "Impossibile verificare le impostazioni salvate. Controlla il backup.",
                ru: "Не удалось проверить сохранённые настройки. Проверьте резервную копию.",
                zhHans: "无法验证保存的设置。请检查备份。", zhHant: "無法驗證已儲存的設定。請檢查備份。",
                ko: "저장 결과를 확인할 수 없습니다. 백업을 확인하세요.") + "\r\n" + backup;
        }
    }

    // 261213Ch 追加
    private void Help_Click(object sender, EventArgs e)
    {
        string url = FormMain.HelpBaseUrl() + "20-macro/4-ai-mcp/";
        try { Process.Start(new ProcessStartInfo(url) { UseShellExecute = true }); }
        catch (System.ComponentModel.Win32Exception) { MessageBox.Show(this, url, Text); }
    }

    // 261213Ch 追加
    private void Close_Click(object sender, EventArgs e) => Close();

    // 261213Ch 追加
    private string ClientName(Client client) => client switch
    {
        Client.ClaudeCode => client0.Text,
        Client.Codex => client1.Text,
        _ => client2.Text
    };

    // 261213Ch 追加。無効なボタンのツールチップに頼らず変更欄に表示する。
    private static string ExtraSettings => Localization.Loc(
        en: "This registration has additional settings and cannot be removed here.", ja: "追加の設定があるため、ここでは解除できません。",
        de: "Wegen zusätzlicher Einstellungen können Sie diese Registrierung hier nicht entfernen.",
        fr: "Les paramètres supplémentaires empêchent de supprimer cette inscription ici.",
        es: "No puede quitar este registro aquí porque tiene ajustes adicionales.",
        pt: "Este registro tem configurações adicionais e não pode ser removido aqui.",
        it: "Non puoi rimuovere qui questa registrazione perché contiene impostazioni aggiuntive.",
        ru: "Эту регистрацию нельзя удалить здесь из-за дополнительных настроек.",
        zhHans: "此注册包含其他设置，无法在此移除。", zhHant: "此註冊含有其他設定，無法在此移除。",
        ko: "추가 설정이 있어 여기서는 등록을 해제할 수 없습니다.");

    // 261213Ch 追加
    private static string UpdateText => Localization.Loc(
        en: "Update", ja: "更新",
        de: "Aktualisieren", fr: "Mettre à jour",
        es: "Actualizar", pt: "Atualizar",
        it: "Aggiorna", ru: "Обновить",
        zhHans: "更新", zhHant: "更新",
        ko: "업데이트");

    // 261213Ch 追加
    private static string Failed => Localization.Loc(
        en: "Could not save. Review the settings and try again.", ja: "保存できません。設定を確認してやり直してください。",
        de: "Speichern fehlgeschlagen. Einstellungen prüfen und erneut versuchen.", fr: "Échec de l’enregistrement. Vérifiez les paramètres et réessayez.",
        es: "No se pudo guardar. Revise la configuración e inténtelo de nuevo.", pt: "Falha ao salvar. Confira as configurações e tente novamente.",
        it: "Salvataggio non riuscito. Verifica le impostazioni e riprova.", ru: "Не удалось сохранить. Проверьте настройки и повторите попытку.",
        zhHans: "无法保存。请检查设置后重试。", zhHant: "無法儲存。請檢查設定後重試。",
        ko: "저장할 수 없습니다. 설정을 확인한 후 다시 시도하세요.");

    // 261213Ch 追加
    private static string Status(SetupState state) => state switch
    {
        SetupState.Missing => Localization.Loc(
            en: "Settings not found", ja: "設定未検出",
            de: "Keine Einstellungen", fr: "Paramètres introuvables",
            es: "Sin configuración", pt: "Configuração não encontrada",
            it: "Impostazioni non trovate", ru: "Настройки не найдены",
            zhHans: "未找到设置", zhHant: "找不到設定",
            ko: "설정 없음"),
        SetupState.Multiple => Localization.Loc(
            en: "Multiple settings files", ja: "設定ファイルが複数あります",
            de: "Mehrere Konfigurationsdateien", fr: "Plusieurs fichiers de configuration",
            es: "Varios archivos de configuración", pt: "Vários arquivos de configuração",
            it: "Più file di configurazione", ru: "Несколько файлов настроек",
            zhHans: "多个设置文件", zhHant: "多個設定檔",
            ko: "설정 파일 여러 개"),
        SetupState.Conflict => Localization.Loc(
            en: "Name already in use", ja: "同名の別の登録があります",
            de: "Name bereits vergeben", fr: "Nom déjà utilisé",
            es: "Nombre en uso", pt: "Nome em uso",
            it: "Nome già in uso", ru: "Имя уже занято",
            zhHans: "名称已被占用", zhHant: "名稱已被使用",
            ko: "이미 사용 중인 이름"),
        SetupState.Add => Localization.Loc(
            en: "Not registered", ja: "未登録",
            de: "Nicht registriert", fr: "Non enregistré",
            es: "Sin registrar", pt: "Não registrado",
            it: "Non registrato", ru: "Не добавлено",
            zhHans: "未注册", zhHant: "未註冊",
            ko: "미등록"),
        SetupState.Update => Localization.Loc(
            en: "Path has changed", ja: "更新できます",
            de: "Pfad geändert", fr: "Chemin modifié",
            es: "Ruta modificada", pt: "Caminho alterado",
            it: "Percorso modificato", ru: "Путь изменился",
            zhHans: "路径已更改", zhHant: "路徑已變更",
            ko: "경로 변경됨"),
        SetupState.Registered => Localization.Loc(
            en: "Registered", ja: "登録済み",
            de: "Registriert", fr: "Enregistré",
            es: "Registrado", pt: "Registrado",
            it: "Registrato", ru: "Добавлено",
            zhHans: "已注册", zhHant: "已註冊",
            ko: "등록됨"),
        _ => Localization.Loc(
            en: "Cannot edit safely", ja: "安全に編集できません",
            de: "Keine sichere Änderung möglich", fr: "Modification risquée",
            es: "No se puede editar con seguridad", pt: "Edição insegura",
            it: "Modifica non sicura", ru: "Нельзя безопасно изменить",
            zhHans: "无法安全编辑", zhHant: "無法安全編輯",
            ko: "안전하게 편집할 수 없음")
    };
}
