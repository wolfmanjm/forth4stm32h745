# daplink version of swd2

import pyocd.core.helpers
from pyocd.core.session import Session
from pyocd.probe.pydapaccess import DAPAccess
from pyocd.core.helpers import ConnectHelper

import sys
import time
import logging
logging.basicConfig(level=logging.WARNING)

session = None

tx_rp = None
tx_wp = None
rx_rp = None
rx_wp = None


def read_pointers():
    global tx_rp, tx_wp, rx_rp, rx_wp
    swd_ptrs = target.read_memory_block8(swd_base, 4)
    # print(f"rx_w: {swd_ptrs[swd_rx_w]}, rx_r: {swd_ptrs[swd_rx_r]}, tx_w: {swd_ptrs[swd_tx_w]}, tx_r: {swd_ptrs[swd_tx_r]}, ")
    tx_rp = swd_ptrs[swd_tx_r]
    tx_wp = swd_ptrs[swd_tx_w]
    rx_rp = swd_ptrs[swd_rx_r]
    rx_wp = swd_ptrs[swd_rx_w]


def write_bytes(data, nb):
    global tx_rp, tx_wp, rx_rp, rx_wp

    while True:
        read_pointers()
        # how many bytes are available to write in total
        n = 255 - ((rx_wp - rx_rp) % 256)
        # wait until there is room
        if n <= 1:
            time.sleep(0.01)
            continue

        # number of bytes we can write before wrapping
        br = 255 - rx_wp
        if br < nb:
            cnt = br
        else:
            cnt = nb

        # write into the buffer
        target.write_memory_block8(swd_rx + rx_wp, data[0:cnt])

        # tell otherside we have written some data
        target.write8(swd_base + swd_rx_w, rx_wp + cnt)
        # print(f"write to: {(swd_base + swd_rx_w):08x}, {rx_wp + cnt}")
        return cnt


def send_command(cmd):
    # write a command
    ln = len(cmd)

    c = bytes(cmd.encode('utf-8'))
    off = 0
    while ln > 0:
        n = write_bytes(c[off:], ln)
        off += n
        ln -= n


def print_data(off, n):
    mem_data = target.read_memory_block8(swd_tx + off, n)
    s = bytes(mem_data).decode('utf-8')
    sys.stdout.write(s)
    sys.stdout.flush()


def print_stuff():
    global tx_rp, tx_wp, rx_rp, rx_wp
    read_pointers()

    # anything to print?
    bl = (tx_wp - tx_rp) % 256
    if bl > 0:
        if tx_rp + bl > 255:
            # we need to split it up into two reads
            o = 256 - tx_rp
            print_data(tx_rp, o)
            print_data((tx_rp + o) % 256, bl - o)
        else:
            # print it all
            print_data(tx_rp, bl)

        # tell otherside we have read it all
        target.write8(swd_base + swd_tx_r, tx_wp)


def read_r11():
    target.halt()  # Ensure the target is halted
    r_value = target.read_core_register("r11")
    target.resume()
    return r_value


session = ConnectHelper.session_with_chosen_probe()
if session is None:
    print("No DAPLink device found.")
    sys.exit(1)

session.open()
target = session.target

# get memory base for SWDCOM
try:
    swd_base = read_r11()
    print(f"swd base address: 0x{swd_base:08X}")

except Exception as e:
    print(f"read register 11 Error: {e}")
    sys.exit(1)

swd_rx_w = 0
swd_rx_r = 1
swd_tx_w = 2
swd_tx_r = 3
swd_rx = swd_base + 4
swd_tx = swd_base + 4 + 256

first = True
while True:
    # time.sleep(0.001)
    print_stuff()
    if first:
        send_command("words\n")
        first = False

session.close()

