import functools
import http.server
import os

ROOT = os.path.dirname(os.path.abspath(__file__))


class Handler(http.server.SimpleHTTPRequestHandler):
    def guess_type(self, path):
        base = super().guess_type(path)
        if base in ("text/html", "text/html; charset=utf-8"):
            return "text/html; charset=utf-8"
        if base.startswith("text/") and "charset" not in base:
            return base + "; charset=utf-8"
        return base

    def end_headers(self):
        self.send_header("X-Content-Type-Options", "nosniff")
        self.send_header("Cache-Control", "no-store")
        super().end_headers()

    def log_message(self, fmt, *args):
        pass


http.server.ThreadingHTTPServer.allow_reuse_address = True
http.server.test(
    HandlerClass=functools.partial(Handler, directory=ROOT),
    ServerClass=http.server.ThreadingHTTPServer,
    port=8099,
    bind="127.0.0.1",
)
