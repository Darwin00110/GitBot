import './App.css'

import { useState, useEffect, useRef } from "react";
 
const INITIAL_CONFIG = {
  hotkey: "DEL",
  url: "https://github.com/Darwin00110/repo",
  branch: "main",
  commit: "feat: update {message}",
  files: "*",
  gitignore: "",
};
 
const TERMINAL_LINES = [
  { delay: 0,    text: "$ git add .",                  color: "text-slate-300" },
  { delay: 600,  text: "✓ staged all files",            color: "text-green-400" },
  { delay: 1000, text: '$ git commit -m "feat: update"',color: "text-slate-300" },
  { delay: 1800, text: "✓ [main 3f2a1b] feat: update",  color: "text-green-400" },
  { delay: 2200, text: "$ git push origin main",         color: "text-slate-300" },
  { delay: 3200, text: "✓ pushed to origin/main",        color: "text-green-400" },
  { delay: 3600, text: "━━ done in 1.2s ━━",             color: "text-orange-400" },
];
 
function TerminalModal({ onClose }: { onClose: () => void }) {
  const [visibleLines, setVisibleLines] = useState<number[]>([]);
 
  useEffect(() => {
    TERMINAL_LINES.forEach((line, i) => {
      setTimeout(() => {
        setVisibleLines((prev) => [...prev, i]);
      }, line.delay);
    });
  }, []);
 
  return (
    <div className="fixed inset-0 z-50 flex items-end justify-center bg-black/80 backdrop-blur-sm">
      <div
        className="w-full rounded-t-3xl bg-[#0D0D0F] border-t border-orange-500/30 p-6 pb-10"
        style={{ animation: "slideUp 0.3s cubic-bezier(0.16,1,0.3,1) forwards" }}
      >
        <div className="flex items-center justify-between mb-4">
          <div className="flex items-center gap-2">
            <span className="w-2 h-2 rounded-full bg-orange-500 animate-pulse" />
            <span className="text-xs font-mono text-orange-400 tracking-widest uppercase">
              running
            </span>
          </div>
          <button
            onClick={onClose}
            className="text-slate-500 text-xs font-mono hover:text-slate-300 transition-colors"
          >
            fechar
          </button>
        </div>
 
        <div className="bg-[#111115] rounded-xl p-4 font-mono text-sm space-y-2 min-h-[180px]">
          {TERMINAL_LINES.map((line, i) =>
            visibleLines.includes(i) ? (
              <div
                key={i}
                className={`${line.color} transition-all duration-300`}
                style={{ animation: "fadeIn 0.2s ease forwards" }}
              >
                {line.text}
              </div>
            ) : null
          )}
          {visibleLines.length < TERMINAL_LINES.length && (
            <span className="inline-block w-2 h-4 bg-orange-400 animate-pulse" />
          )}
        </div>
      </div>
 
      <style>{`
        @keyframes slideUp {
          from { transform: translateY(100%); opacity: 0; }
          to   { transform: translateY(0);    opacity: 1; }
        }
        @keyframes fadeIn {
          from { opacity: 0; transform: translateX(-6px); }
          to   { opacity: 1; transform: translateX(0);    }
        }
      `}</style>
    </div>
  );
}
 
function ConfigField({
  label,
  value,
  onChange,
  placeholder,
  mono = false,
}: {
  label: string;
  value: string;
  onChange: (v: string) => void;
  placeholder?: string;
  mono?: boolean;
}) {
  const [focused, setFocused] = useState(false);
 
  return (
    <div
      className={`rounded-2xl border transition-all duration-200 p-4 ${
        focused
          ? "border-orange-500/60 bg-[#1A1A2E]"
          : "border-white/5 bg-[#111115]"
      }`}
    >
      <label className="text-[10px] font-mono tracking-widest uppercase text-slate-500 block mb-1">
        {label}
      </label>
      <input
        value={value}
        onChange={(e) => onChange(e.target.value)}
        onFocus={() => setFocused(true)}
        onBlur={() => setFocused(false)}
        placeholder={placeholder}
        className={`w-full bg-transparent text-sm text-slate-100 outline-none placeholder:text-slate-600 ${
          mono ? "font-mono" : ""
        }`}
      />
    </div>
  );
}
 
function StatusBadge({ saved }: { saved: boolean }) {
  return (
    <div
      className={`flex items-center gap-1.5 text-[10px] font-mono tracking-widest uppercase transition-all duration-300 ${
        saved ? "text-green-400" : "text-slate-600"
      }`}
    >
      <span
        className={`w-1.5 h-1.5 rounded-full ${
          saved ? "bg-green-400" : "bg-slate-600"
        }`}
      />
      {saved ? "configuração salva" : "não salvo"}
    </div>
  );
}
 
export default function App() {
  const [config, setConfig] = useState(INITIAL_CONFIG);
  const [saved, setSaved] = useState(true);
  const [running, setRunning] = useState(false);
  const [pressing, setPressing] = useState(false);
  const prevConfig = useRef(INITIAL_CONFIG);
 
  useEffect(() => {
    if (JSON.stringify(config) !== JSON.stringify(prevConfig.current)) {
      setSaved(false);
    }
  }, [config]);
 
  function handleSave() {
    prevConfig.current = config;
    const Saida = window.electron_api.runExe();
    console.log(Saida)
    setSaved(true);
  }
 
  function handleRun() {
    setPressing(true);
    const saida = window.electron_api.runExe()
    console.log(`olha o trem aqui meu camarada ${saida}`)
    setTimeout(() => {
      setPressing(false);
      setRunning(true);
    }, 150);
  }
 
  function set(key: keyof typeof config) {
    return (value: string) => setConfig((prev) => ({ ...prev, [key]: value }));
  }
 
  return (
    <div className="min-h-screen bg-[#0D0D0F] text-white flex flex-col">
      {running && <TerminalModal onClose={() => setRunning(false)} />}
 
      {/* Header */}
      <div className="px-6 pt-14 pb-4">
        <div className="flex items-center justify-between">
          <div>
            <p className="text-[10px] font-mono tracking-widest uppercase text-orange-400 mb-0.5">
              git automation
            </p>
            <h1 className="text-2xl font-bold tracking-tight text-white">
              GitBot
            </h1>
          </div>
          <StatusBadge saved={saved} />
        </div>
      </div>
 
      {/* Hotkey destaque */}
      <div className="px-6 mb-6">
        <div className="rounded-2xl bg-gradient-to-br from-orange-500/10 to-orange-500/5 border border-orange-500/20 p-4 flex items-center justify-between">
          <div>
            <p className="text-[10px] font-mono tracking-widest uppercase text-orange-400/70 mb-1">
              tecla de ativação
            </p>
            <p className="text-3xl font-mono font-bold text-orange-400">
              {config.hotkey || "—"}
            </p>
          </div>
          <input
            value={config.hotkey}
            onChange={(e) => set("hotkey")(e.target.value.toUpperCase())}
            maxLength={6}
            placeholder="DEL"
            className="w-20 text-center bg-orange-500/10 border border-orange-500/30 rounded-xl px-3 py-2 text-sm font-mono text-orange-300 outline-none placeholder:text-orange-800 focus:border-orange-500/60 transition-all"
          />
        </div>
      </div>
 
      {/* Config fields */}
      <div className="px-6 space-y-3 flex-1">
        <ConfigField
          label="URL do repositório"
          value={config.url}
          onChange={set("url")}
          placeholder="https://github.com/usuario/repo"
          mono
        />
        <div className="grid grid-cols-2 gap-3">
          <ConfigField
            label="Branch"
            value={config.branch}
            onChange={set("branch")}
            placeholder="main"
            mono
          />
          <ConfigField
            label="Arquivos"
            value={config.files}
            onChange={set("files")}
            placeholder="* (todos)"
            mono
          />
        </div>
        <ConfigField
          label="Mensagem do commit"
          value={config.commit}
          onChange={set("commit")}
          placeholder='feat: minha mudança'
        />
        <ConfigField
          label="Path do .gitignore"
          value={config.gitignore}
          onChange={set("gitignore")}
          placeholder="opcional"
          mono
        />
      </div>
 
      {/* Footer actions */}
      <div className="px-6 pt-6 pb-10 space-y-3">
        {!saved && (
          <button
            onClick={handleSave}
            className="w-full py-3.5 rounded-2xl border border-white/10 text-sm font-mono text-slate-300 active:bg-white/5 transition-all"
          >
            salvar configuração
          </button>
        )}
 
        {/* Botão principal */}
        <button
          onPointerDown={handleRun}
          className={`w-full py-4 rounded-2xl font-mono font-bold text-base tracking-wide transition-all duration-150 ${
            pressing
              ? "scale-95 bg-orange-600 shadow-none"
              : "bg-orange-500 shadow-[0_0_32px_rgba(249,115,22,0.35)] active:scale-95"
          } text-white`}
        >
          {pressing ? "executando..." : `Enviar configuração`}
        </button>
 
        <p className="text-center text-[10px] font-mono text-slate-600">
          git add → commit → push
        </p>
      </div>
    </div>
  );
}
 
