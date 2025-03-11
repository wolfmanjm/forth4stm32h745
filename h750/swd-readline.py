#! /usr/bin/python -u

import subprocess
import selectors
import os
import time
import readline
import sys
import atexit
import threading

history_file = ".swdhistory"

process = None


def write2proc(line):
    global process
    process.stdin.write(f"{line}\n")
    process.stdin.flush()


def sendchar(ch):
    global process
    process.stdin.write(ch)
    process.stdin.flush()


def run(cmd):
    global process

    # stdout and stderr go straight to the terminal, but we pipe stdin so we can send commands
    with subprocess.Popen(cmd, stdin=subprocess.PIPE, stdout=None, stderr=None, shell=False, universal_newlines=True, bufsize=0, encoding='utf-8', errors='replace') as p:
        process = p
        p.wait()

    print('command complete')


# tab completion for forth words here
# we could add all known words, or just have a file with common words we want easy access to.
def completer(text, state):
    # TODO read in a list of common forth words here
    options = [word for word in ["words", "compiletoram", "dup", "swap"] if word.startswith(text)]
    if state < len(options):
        return options[state]
    return None


def main():
    global process
    try:
        readline.read_history_file(history_file)
        readline.set_history_length(1000)
    except FileNotFoundError:
        pass  # No history file yet

    readline.set_completer(completer)
    readline.parse_and_bind("tab: complete")

    t = threading.Thread(target=run, daemon=True, args=("swd2", ))
    t.start()

    print("SWD2 frontend with line editing and history. Type 'ctrl-D' to quit.")

    while True:
        try:
            line = input()
            write2proc(line)
        except EOFError:
            sendchar("\x04")
            process.kill()
            break  # Handle Ctrl+D for exit
        except KeyboardInterrupt:
            sendchar("\x03")

    print("Goodbye!")
    t.join()


atexit.register(readline.write_history_file, history_file)

if __name__ == '__main__':
    main()
