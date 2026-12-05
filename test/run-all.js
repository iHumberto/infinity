#!/usr/bin/env node
/**
 * Runs every test file and fails if any of them fails.
 *
 * Each file is its own process (they install globals and DOM mocks that
 * would clash in a single one). All files run even after a failure, so the
 * CI log shows every broken suite at once.
 *
 * Run: npm test  (or node test/run-all.js)
 */
const { spawnSync } = require('child_process');
const fs = require('fs');
const path = require('path');

const root = __dirname;
const files = ['run-tests.js'];
for (const dir of ['unit', 'integration', 'regression']) {
    const full = path.join(root, dir);
    if (!fs.existsSync(full)) continue;
    for (const f of fs.readdirSync(full).sort()) {
        if (f.endsWith('.test.js')) files.push(path.join(dir, f));
    }
}

const failed = [];
for (const f of files) {
    console.log(`\n━━━ ${f} ━━━`);
    const r = spawnSync(process.execPath, [path.join(root, f)], { stdio: 'inherit' });
    if (r.status !== 0) failed.push(`${f} (exit ${r.status ?? r.signal})`);
}

console.log(`\n${files.length - failed.length}/${files.length} arquivos de teste passaram.`);
if (failed.length) {
    console.error('Falharam:\n  ' + failed.join('\n  '));
    process.exit(1);
}
