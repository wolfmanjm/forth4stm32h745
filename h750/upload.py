#! /usr/bin/python3
# this script will concatenate the file specified into the upload.fs
# it strips comments and handles #require
#

import argparse
import os
import re
import sys

parser = argparse.ArgumentParser()
parser.add_argument("file", metavar="FILE", help="file to send")
# parser.add_argument("-I", "--include-path", metavar="DIR", action="append", default=["."], help="append directory to include paths")
args = parser.parse_args()

errors = 0
included = []
rc = re.compile(r"\s+(\\ .*)")  # remove \ comment at end of line
rc2 = re.compile(r"[ \t]\( .* \)")  # remove ( ) comment in line


def process_file(input_filename, outfile):
    with open(input_filename, 'r') as infile:
        for line in infile:
            if re.match(r"^\s*\\\s.*", line):
                continue

            elif re.match(r"^\s*$", line):
                continue

            elif "compiletoflash" in line:
                sys.stderr.write(f"** Warning: compiletoflash stripped from file {input_filename}\n")
                continue

            elif "compiletoram" in line:
                sys.stderr.write(f"** Warning: compiletoram stripped from file {input_filename}\n")
                continue

            elif line.strip().startswith('#require '):
                fn = line.strip().split(' ', 1)[1]
                if fn not in included:
                    sys.stderr.write(f"*** Including {fn} ***\n")
                    included.append(fn)
                    try:
                        process_file(fn, outfile)
                    except FileNotFoundError:
                        sys.stderr.write(f"** Warning: File {fn} not found.\n")
                        errors += 1

            else:
                line = rc.sub('', line)
                line = rc2.sub('', line)
                outfile.write(line)


with open('upload.fs', 'w') as outfile:
    process_file(args.file, outfile)

if errors == 0:
    os.system('pkill -QUIT swd2')
