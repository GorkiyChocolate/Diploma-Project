"""Run from a checkout with Rust 2024 support and Cargo dependencies available."""
from pathlib import Path
from tempfile import TemporaryDirectory
import os, subprocess, json
from contract import convert, sample
root = Path(__file__).resolve().parents[2]
cli = root / 'cli'
with TemporaryDirectory() as tmp:
    work = Path(tmp)
    env = dict(os.environ, CARGO_TARGET_DIR=str(work / 'target'))
    for args in [['test','--test','cli_file_tests'], ['build','--bin','devinit']]:
        subprocess.run(['cargo',*args],cwd=cli,env=env,check=True)
    exe = work / 'target' / 'debug' / ('devinit.exe' if os.name=='nt' else 'devinit')
    service = convert(json.dumps(sample),'redis','7')['services'][0]
    (work/'compile.yaml').write_text('services:\n  - name: {name}\n    image: {image}\n'.format(**service))
    out = work/'docker-compose.yaml'
    for args in [['check'],['compile','--dry-run'],['compile']]:
        subprocess.run([exe,*args],cwd=work,check=True)
        if args != ['compile'] and out.exists():
            raise RuntimeError('premature write')
    if 'redis:7' not in out.read_text():
        raise RuntimeError('lost image')
    out.write_text('# protected\n')
    if subprocess.run([exe,'compile'],cwd=work).returncode == 0 or out.read_text() != '# protected\n':
        raise RuntimeError('overwrite protection failed')
    print('PASS')
