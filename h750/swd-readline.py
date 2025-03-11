#! /usr/bin/python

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

    with subprocess.Popen(cmd, stdin=subprocess.PIPE, stdout=subprocess.PIPE, stderr=subprocess.PIPE, shell=False, universal_newlines=True, bufsize=0, encoding='utf-8', errors='replace') as p:
        process = p

        while True:
            s = p.stdout.readline()
            sys.stdout.write(s)
            sys.stdout.flush()

    print('command complete')


def completer(text, state):
    # TODO read in a list of common forth words here
    options = [word for word in ["words", "compiletoram", "dup", "swap"] if word.startswith(text)]
    if state < len(options):
        return options[state]
    return None


def main():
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
            break  # Handle Ctrl+D for exit
        except KeyboardInterrupt:
            sendchar("\x03")

    print("Goodbye!")


atexit.register(readline.write_history_file, history_file)

if __name__ == '__main__':
    main()
