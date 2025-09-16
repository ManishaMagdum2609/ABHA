
export default {
  bootstrap: () => import('./main.server.mjs').then(m => m.default),
  inlineCriticalCss: true,
  baseHref: '/',
  locale: undefined,
  routes: [
  {
    "renderMode": 2,
    "redirectTo": "/abha",
    "route": "/"
  },
  {
    "renderMode": 2,
    "preload": [
      "chunk-RTWMCAJF.js"
    ],
    "route": "/abha"
  }
],
  entryPointToBrowserMapping: undefined,
  assets: {
    'index.csr.html': {size: 539, hash: '3c55a46cb3a82a777e7836b507a35bc302ff6ccc591d0fab87da44754d9c2d3e', text: () => import('./assets-chunks/index_csr_html.mjs').then(m => m.default)},
    'index.server.html': {size: 1052, hash: '2df7126f35df2070bffc0c9effb3091c0edec88853f26f90f703ba9805ca1523', text: () => import('./assets-chunks/index_server_html.mjs').then(m => m.default)},
    'abha/index.html': {size: 2709, hash: 'de287330833f7b3f93cd6705fe2a50b6d929e3485a6cfd8416f9394f6ad191da', text: () => import('./assets-chunks/abha_index_html.mjs').then(m => m.default)},
    'styles-5INURTSO.css': {size: 0, hash: 'menYUTfbRu8', text: () => import('./assets-chunks/styles-5INURTSO_css.mjs').then(m => m.default)}
  },
};
