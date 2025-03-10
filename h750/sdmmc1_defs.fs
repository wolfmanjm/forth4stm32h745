: bit ( u -- u ) 1 swap lshift  1-foldable ;	\ turn a bit position into a binary number.

$52007000 constant SDMMC1 ( SDMMC1 ) 
SDMMC1 $0 + constant SDMMC1_POWER ( read-write )  \ SDMMC power control register
SDMMC1 $4 + constant SDMMC1_CLKCR ( read-write )  \ The SDMMC_CLKCR register controls the  SDMMC_CK output clock, the SDMMC_RX_CLK receive clock,  and the bus width.
SDMMC1 $8 + constant SDMMC1_ARGR ( read-write )  \ The SDMMC_ARGR register contains a 32-bit  command argument, which is sent to a card as part of a  command message.
SDMMC1 $C + constant SDMMC1_CMDR ( read-write )  \ The SDMMC_CMDR register contains the command  index and command type bits. The command index is sent to  a card as part of a command message. The command type  bits control the command path state machine  CPSM.
SDMMC1 $14 + constant SDMMC1_RESP1R ( read-only )  \ The SDMMC_RESP1/2/3/4R registers contain the  status of a card, which is part of the received  response.
SDMMC1 $18 + constant SDMMC1_RESP2R ( read-only )  \ The SDMMC_RESP1/2/3/4R registers contain the  status of a card, which is part of the received  response.
SDMMC1 $1C + constant SDMMC1_RESP3R ( read-only )  \ The SDMMC_RESP1/2/3/4R registers contain the  status of a card, which is part of the received  response.
SDMMC1 $20 + constant SDMMC1_RESP4R ( read-only )  \ The SDMMC_RESP1/2/3/4R registers contain the  status of a card, which is part of the received  response.
SDMMC1 $24 + constant SDMMC1_DTIMER ( read-write )  \ The SDMMC_DTIMER register contains the data  timeout period, in card bus clock periods. A counter  loads the value from the SDMMC_DTIMER register, and  starts decrementing when the data path state machine  DPSM enters the Wait_R or Busy state. If the timer  reaches 0 while the DPSM is in either of these states,  the timeout status flag is set.
SDMMC1 $28 + constant SDMMC1_DLENR ( read-write )  \ The SDMMC_DLENR register contains the number  of data bytes to be transferred. The value is loaded into  the data counter when data transfer starts.
SDMMC1 $2C + constant SDMMC1_DCTRL ( read-write )  \ The SDMMC_DCTRL register control the data  path state machine DPSM.
SDMMC1 $30 + constant SDMMC1_DCNTR ( read-only )  \ The SDMMC_DCNTR register loads the value  from the data length register see SDMMC_DLENR when the  DPSM moves from the Idle state to the Wait_R or Wait_S  state. As data is transferred, the counter decrements the  value until it reaches 0. The DPSM then moves to the Idle  state and when there has been no error, the data status  end flag DATAEND is set.
SDMMC1 $34 + constant SDMMC1_STAR ( read-only )  \ The SDMMC_STAR register is a read-only  register. It contains two types of flag:Static flags  bits [29,21,11:0]: these bits remain asserted until  they are cleared by writing to the SDMMC interrupt Clear  register see SDMMC_ICRDynamic flags bits [20:12]:  these bits change state depending on the state of the  underlying logic for example, FIFO full and empty flags  are asserted and de-asserted as data while written to the  FIFO
SDMMC1 $38 + constant SDMMC1_ICR ( read-write )  \ The SDMMC_ICR register is a write-only  register. Writing a bit with 1 clears the corresponding  bit in the SDMMC_STAR status register.
SDMMC1 $3C + constant SDMMC1_MASKR ( read-write )  \ The interrupt mask register determines which  status flags generate an interrupt request by setting the  corresponding bit to 1.
SDMMC1 $40 + constant SDMMC1_ACKTIMER ( read-write )  \ The SDMMC_ACKTIMER register contains the  acknowledgment timeout period, in SDMMC_CK bus clock  periods. A counter loads the value from the  SDMMC_ACKTIMER register, and starts decrementing when the  data path state machine DPSM enters the Wait_Ack state.  If the timer reaches 0 while the DPSM is in this states,  the acknowledgment timeout status flag is  set.
SDMMC1 $50 + constant SDMMC1_IDMACTRLR ( read-write )  \ The receive and transmit FIFOs can be read  or written as 32-bit wide registers. The FIFOs contain 32  entries on 32 sequential addresses. This allows the CPU  to use its load and store multiple operands to read  from/write to the FIFO.
SDMMC1 $54 + constant SDMMC1_IDMABSIZER ( read-write )  \ The SDMMC_IDMABSIZER register contains the  buffers size when in double buffer  configuration.
SDMMC1 $58 + constant SDMMC1_IDMABASE0R ( read-write )  \ The SDMMC_IDMABASE0R register contains the  memory buffer base address in single buffer configuration  and the buffer 0 base address in double buffer  configuration.
SDMMC1 $5C + constant SDMMC1_IDMABASE1R ( read-write )  \ The SDMMC_IDMABASE1R register contains the  double buffer configuration second buffer memory base  address.
SDMMC1 $80 + constant SDMMC1_FIFOR ( read-write )  \ The receive and transmit FIFOs can be only  read or written as word 32-bit wide registers. The  FIFOs contain 16 entries on sequential addresses. This  allows the CPU to use its load and store multiple  operands to read from/write to the FIFO.When accessing  SDMMC_FIFOR with half word or byte access an AHB bus  fault is generated.
SDMMC1 $3F4 + constant SDMMC1_VER ( read-only )  \ SDMMC IP version register
SDMMC1 $3F8 + constant SDMMC1_ID ( read-only )  \ SDMMC IP identification  register
SDMMC1 $10 + constant SDMMC1_RESPCMDR ( read-only )  \ SDMMC command response  register


\ SDMMC1_POWER (read-write) Reset:0x00000000
: SDMMC1_POWER_PWRCTRL ( %bb -- x addr ) SDMMC1_POWER ; \ SDMMC1_POWER_PWRCTRL, SDMMC state control bits. These bits can  only be written when the SDMMC is not in the power-on  state PWRCTRL?11. These bits are used to define the  functional state of the SDMMC signals: Any further  write will be ignored, PWRCTRL value will keep  11.
: SDMMC1_POWER_VSWITCH ( -- x addr ) 2 bit SDMMC1_POWER ; \ SDMMC1_POWER_VSWITCH, Voltage switch sequence start. This bit  is used to start the timing critical section of the  voltage switch sequence:
: SDMMC1_POWER_VSWITCHEN ( -- x addr ) 3 bit SDMMC1_POWER ; \ SDMMC1_POWER_VSWITCHEN, Voltage switch procedure enable. This  bit can only be written by firmware when CPSM is  disabled CPSMEN = 0. This bit is used to stop the  SDMMC_CK after the voltage switch command  response:
: SDMMC1_POWER_DIRPOL ( -- x addr ) 4 bit SDMMC1_POWER ; \ SDMMC1_POWER_DIRPOL, Data and command direction signals  polarity selection. This bit can only be written when  the SDMMC is in the power-off state PWRCTRL =  00.

\ SDMMC1_CLKCR (read-write) Reset:0x00000000
: SDMMC1_CLKCR_CLKDIV ( %bbbbbbbbbb -- x addr ) SDMMC1_CLKCR ; \ SDMMC1_CLKCR_CLKDIV, Clock divide factor This bit can only be  written when the CPSM and DPSM are not active  CPSMACT = 0 and DPSMACT = 0. This field defines the  divide factor between the input clock SDMMCCLK and  the output clock SDMMC_CK: SDMMC_CK frequency =  SDMMCCLK / [2 * CLKDIV]. $x: etc.. xxx:  etc..
: SDMMC1_CLKCR_PWRSAV ( -- x addr ) 12 bit SDMMC1_CLKCR ; \ SDMMC1_CLKCR_PWRSAV, Power saving configuration bit This bit  can only be written when the CPSM and DPSM are not  active CPSMACT = 0 and DPSMACT = 0 For power  saving, the SDMMC_CK clock output can be disabled  when the bus is idle by setting PWRSAV:
: SDMMC1_CLKCR_WIDBUS ( %bb -- x addr ) 14 lshift SDMMC1_CLKCR ; \ SDMMC1_CLKCR_WIDBUS, Wide bus mode enable bit This bit can  only be written when the CPSM and DPSM are not active  CPSMACT = 0 and DPSMACT = 0
: SDMMC1_CLKCR_NEGEDGE ( -- x addr ) 16 bit SDMMC1_CLKCR ; \ SDMMC1_CLKCR_NEGEDGE, SDMMC_CK dephasing selection bit for  data and Command. This bit can only be written when  the CPSM and DPSM are not active CPSMACT = 0 and  DPSMACT = 0. When clock division = 1 CLKDIV = 0,  this bit has no effect. Data and Command change on  SDMMC_CK falling edge. When clock division &gt;1  CLKDIV &gt; 0 &amp; DDR = 0: - SDMMC_CK  edge occurs on SDMMCCLK rising edge. When clock  division >1 CLKDIV > 0 & DDR = 1: - Data  changed on the SDMMCCLK falling edge succeeding a  SDMMC_CK edge. - SDMMC_CK edge occurs on SDMMCCLK  rising edge. - Data changed on the SDMMC_CK falling  edge succeeding a SDMMC_CK edge. - SDMMC_CK edge  occurs on SDMMCCLK rising edge.
: SDMMC1_CLKCR_HWFC_EN ( -- x addr ) 17 bit SDMMC1_CLKCR ; \ SDMMC1_CLKCR_HWFC_EN, Hardware flow control enable This bit  can only be written when the CPSM and DPSM are not  active CPSMACT = 0 and DPSMACT = 0 When Hardware  flow control is enabled, the meaning of the TXFIFOE  and RXFIFOF flags change, please see SDMMC status  register definition in Section56.8.11.
: SDMMC1_CLKCR_DDR ( -- x addr ) 18 bit SDMMC1_CLKCR ; \ SDMMC1_CLKCR_DDR, Data rate signaling selection This bit  can only be written when the CPSM and DPSM are not  active CPSMACT = 0 and DPSMACT = 0 DDR rate shall  only be selected with 4-bit or 8-bit wide bus mode.  WIDBUS &gt; 00. DDR = 1 has no effect when  WIDBUS = 00 1-bit wide bus. DDR rate shall only be  selected with clock division &gt;1. CLKDIV  &gt; 0
: SDMMC1_CLKCR_BUSSPEED ( -- x addr ) 19 bit SDMMC1_CLKCR ; \ SDMMC1_CLKCR_BUSSPEED, Bus speed mode selection between DS, HS,  SDR12, SDR25 and SDR50, DDR50, SDR104. This bit can  only be written when the CPSM and DPSM are not active  CPSMACT = 0 and DPSMACT = 0
: SDMMC1_CLKCR_SELCLKRX ( %bb -- x addr ) 20 lshift SDMMC1_CLKCR ; \ SDMMC1_CLKCR_SELCLKRX, Receive clock selection. These bits can  only be written when the CPSM and DPSM are not active  CPSMACT = 0 and DPSMACT = 0

\ SDMMC1_ARGR (read-write) Reset:0x00000000
: SDMMC1_ARGR_CMDARG ( %bbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbb -- x addr ) SDMMC1_ARGR ; \ SDMMC1_ARGR_CMDARG, Command argument. These bits can only be  written by firmware when CPSM is disabled CPSMEN =  0. Command argument sent to a card as part of a  command message. If a command contains an argument,  it must be loaded into this register before writing a  command to the command register.

\ SDMMC1_CMDR (read-write) Reset:0x00000000
: SDMMC1_CMDR_CMDINDEX ( %bbbbbb -- x addr ) SDMMC1_CMDR ; \ SDMMC1_CMDR_CMDINDEX, Command index. This bit can only be  written by firmware when CPSM is disabled CPSMEN =  0. The command index is sent to the card as part of  a command message.
: SDMMC1_CMDR_CMDTRANS ( -- x addr ) 6 bit SDMMC1_CMDR ; \ SDMMC1_CMDR_CMDTRANS, The CPSM treats the command as a data  transfer command, stops the interrupt period, and  signals DataEnable to the DPSM This bit can only be  written by firmware when CPSM is disabled CPSMEN =  0. If this bit is set, the CPSM issues an end of  interrupt period and issues DataEnable signal to the  DPSM when the command is sent.
: SDMMC1_CMDR_CMDSTOP ( -- x addr ) 7 bit SDMMC1_CMDR ; \ SDMMC1_CMDR_CMDSTOP, The CPSM treats the command as a Stop  Transmission command and signals Abort to the DPSM.  This bit can only be written by firmware when CPSM is  disabled CPSMEN = 0. If this bit is set, the CPSM  issues the Abort signal to the DPSM when the command  is sent.
: SDMMC1_CMDR_WAITRESP ( %bb -- x addr ) 8 lshift SDMMC1_CMDR ; \ SDMMC1_CMDR_WAITRESP, Wait for response bits. This bit can  only be written by firmware when CPSM is disabled  CPSMEN = 0. They are used to configure whether the  CPSM is to wait for a response, and if yes, which  kind of response.
: SDMMC1_CMDR_WAITINT ( -- x addr ) 10 bit SDMMC1_CMDR ; \ SDMMC1_CMDR_WAITINT, CPSM waits for interrupt request. If  this bit is set, the CPSM disables command timeout  and waits for an card interrupt request Response.  If this bit is cleared in the CPSM Wait state, will  cause the abort of the interrupt mode.
: SDMMC1_CMDR_WAITPEND ( -- x addr ) 11 bit SDMMC1_CMDR ; \ SDMMC1_CMDR_WAITPEND, CPSM Waits for end of data transfer  CmdPend internal signal from DPSM. This bit when  set, the CPSM waits for the end of data transfer  trigger before it starts sending a command. WAITPEND  is only taken into account when DTMODE = MMC stream  data transfer, WIDBUS = 1-bit wide bus mode, DPSMACT  = 1 and DTDIR = from host to card.
: SDMMC1_CMDR_CPSMEN ( -- x addr ) 12 bit SDMMC1_CMDR ; \ SDMMC1_CMDR_CPSMEN, Command path state machine CPSM Enable  bit This bit is written 1 by firmware, and cleared by  hardware when the CPSM enters the Idle state. If this  bit is set, the CPSM is enabled. When DTEN = 1, no  command will be transfered nor boot procedure will be  started. CPSMEN is cleared to 0.
: SDMMC1_CMDR_DTHOLD ( -- x addr ) 13 bit SDMMC1_CMDR ; \ SDMMC1_CMDR_DTHOLD, Hold new data block transmission and  reception in the DPSM. If this bit is set, the DPSM  will not move from the Wait_S state to the Send state  or from the Wait_R state to the Receive  state.
: SDMMC1_CMDR_BOOTMODE ( -- x addr ) 14 bit SDMMC1_CMDR ; \ SDMMC1_CMDR_BOOTMODE, Select the boot mode procedure to be  used. This bit can only be written by firmware when  CPSM is disabled CPSMEN = 0
: SDMMC1_CMDR_BOOTEN ( -- x addr ) 15 bit SDMMC1_CMDR ; \ SDMMC1_CMDR_BOOTEN, Enable boot mode  procedure.
: SDMMC1_CMDR_CMDSUSPEND ( -- x addr ) 16 bit SDMMC1_CMDR ; \ SDMMC1_CMDR_CMDSUSPEND, The CPSM treats the command as a Suspend  or Resume command and signals interrupt period  start/end. This bit can only be written by firmware  when CPSM is disabled CPSMEN = 0. CMDSUSPEND = 1  and CMDTRANS = 0 Suspend command, start interrupt  period when response bit BS=0. CMDSUSPEND = 1 and  CMDTRANS = 1 Resume command with data, end interrupt  period when response bit DF=1.

\ SDMMC1_RESP1R (read-only) Reset:0x00000000
: SDMMC1_RESP1R_CARDSTATUS1? ( --  x ) SDMMC1_RESP1R @ ; \ SDMMC1_RESP1R_CARDSTATUS1, see Table 432

\ SDMMC1_RESP2R (read-only) Reset:0x00000000
: SDMMC1_RESP2R_CARDSTATUS2? ( --  x ) SDMMC1_RESP2R @ ; \ SDMMC1_RESP2R_CARDSTATUS2, see Table404.

\ SDMMC1_RESP3R (read-only) Reset:0x00000000
: SDMMC1_RESP3R_CARDSTATUS3? ( --  x ) SDMMC1_RESP3R @ ; \ SDMMC1_RESP3R_CARDSTATUS3, see Table404.

\ SDMMC1_RESP4R (read-only) Reset:0x00000000
: SDMMC1_RESP4R_CARDSTATUS4? ( --  x ) SDMMC1_RESP4R @ ; \ SDMMC1_RESP4R_CARDSTATUS4, see Table404.

\ SDMMC1_DTIMER (read-write) Reset:0x00000000
: SDMMC1_DTIMER_DATATIME ( %bbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbb -- x addr ) SDMMC1_DTIMER ; \ SDMMC1_DTIMER_DATATIME, Data and R1b busy timeout period This  bit can only be written when the CPSM and DPSM are  not active CPSMACT = 0 and DPSMACT = 0. Data and  R1b busy timeout period expressed in card bus clock  periods.

\ SDMMC1_DLENR (read-write) Reset:0x00000000
: SDMMC1_DLENR_DATALENGTH ( %bbbbbbbbbbbbbbbbbbbbbbbbb -- x addr ) SDMMC1_DLENR ; \ SDMMC1_DLENR_DATALENGTH, Data length value This register can only  be written by firmware when DPSM is inactive DPSMACT  = 0. Number of data bytes to be transferred. When  DDR = 1 DATALENGTH is truncated to a multiple of 2.  The last odd byte is not transfered When DATALENGTH  = 0 no data will be transfered, when requested by a  CPSMEN and CMDTRANS = 1 also no command will be  transfered. DTEN and CPSMEN are cleared to  0.

\ SDMMC1_DCTRL (read-write) Reset:0x00000000
: SDMMC1_DCTRL_DTEN ( -- x addr ) 0 bit SDMMC1_DCTRL ; \ SDMMC1_DCTRL_DTEN, Data transfer enable bit This bit can  only be written by firmware when DPSM is inactive  DPSMACT = 0. This bit is cleared by Hardware when  data transfer completes. This bit shall only be used  to transfer data when no associated data transfer  command is used, i.e. shall not be used with SD or  eMMC cards.
: SDMMC1_DCTRL_DTDIR ( -- x addr ) 1 bit SDMMC1_DCTRL ; \ SDMMC1_DCTRL_DTDIR, Data transfer direction selection This  bit can only be written by firmware when DPSM is  inactive DPSMACT = 0.
: SDMMC1_DCTRL_DTMODE ( %bb -- x addr ) 2 lshift SDMMC1_DCTRL ; \ SDMMC1_DCTRL_DTMODE, Data transfer mode selection. This bit  can only be written by firmware when DPSM is inactive  DPSMACT = 0.
: SDMMC1_DCTRL_DBLOCKSIZE ( %bbbb -- x addr ) 4 lshift SDMMC1_DCTRL ; \ SDMMC1_DCTRL_DBLOCKSIZE, Data block size This bit can only be  written by firmware when DPSM is inactive DPSMACT =  0. Define the data block length when the block data  transfer mode is selected: When DATALENGTH is not a  multiple of DBLOCKSIZE, the transfered data is  truncated at a multiple of DBLOCKSIZE. Any remain  data will not be transfered. When DDR = 1,  DBLOCKSIZE = 0000 shall not be used. No data will be  transfered
: SDMMC1_DCTRL_RWSTART ( -- x addr ) 8 bit SDMMC1_DCTRL ; \ SDMMC1_DCTRL_RWSTART, Read wait start. If this bit is set,  read wait operation starts.
: SDMMC1_DCTRL_RWSTOP ( -- x addr ) 9 bit SDMMC1_DCTRL ; \ SDMMC1_DCTRL_RWSTOP, Read wait stop This bit is written by  firmware and auto cleared by hardware when the DPSM  moves from the READ_WAIT state to the WAIT_R or IDLE  state.
: SDMMC1_DCTRL_RWMOD ( -- x addr ) 10 bit SDMMC1_DCTRL ; \ SDMMC1_DCTRL_RWMOD, Read wait mode. This bit can only be  written by firmware when DPSM is inactive DPSMACT =  0.
: SDMMC1_DCTRL_SDIOEN ( -- x addr ) 11 bit SDMMC1_DCTRL ; \ SDMMC1_DCTRL_SDIOEN, SD I/O interrupt enable functions This  bit can only be written by firmware when DPSM is  inactive DPSMACT = 0. If this bit is set, the DPSM  enables the SD I/O card specific interrupt  operation.
: SDMMC1_DCTRL_BOOTACKEN ( -- x addr ) 12 bit SDMMC1_DCTRL ; \ SDMMC1_DCTRL_BOOTACKEN, Enable the reception of the boot  acknowledgment. This bit can only be written by  firmware when DPSM is inactive DPSMACT =  0.
: SDMMC1_DCTRL_FIFORST ( -- x addr ) 13 bit SDMMC1_DCTRL ; \ SDMMC1_DCTRL_FIFORST, FIFO reset, will flush any remaining  data. This bit can only be written by firmware when  IDMAEN= 0 and DPSM is active DPSMACT = 1. This bit  will only take effect when a transfer error or  transfer hold occurs.

\ SDMMC1_DCNTR (read-only) Reset:0x00000000
: SDMMC1_DCNTR_DATACOUNT? ( --  x ) SDMMC1_DCNTR @ ; \ SDMMC1_DCNTR_DATACOUNT, Data count value When read, the number  of remaining data bytes to be transferred is  returned. Write has no effect.

\ SDMMC1_STAR (read-only) Reset:0x00000000
: SDMMC1_STAR_CCRCFAIL? ( --  1|0 ) 0 bit SDMMC1_STAR bit@ ; \ SDMMC1_STAR_CCRCFAIL, Command response received CRC check  failed. Interrupt flag is cleared by writing  corresponding interrupt clear bit in  SDMMC_ICR.
: SDMMC1_STAR_DCRCFAIL? ( --  1|0 ) 1 bit SDMMC1_STAR bit@ ; \ SDMMC1_STAR_DCRCFAIL, Data block sent/received CRC check  failed. Interrupt flag is cleared by writing  corresponding interrupt clear bit in  SDMMC_ICR.
: SDMMC1_STAR_CTIMEOUT? ( --  1|0 ) 2 bit SDMMC1_STAR bit@ ; \ SDMMC1_STAR_CTIMEOUT, Command response timeout. Interrupt flag  is cleared by writing corresponding interrupt clear  bit in SDMMC_ICR. The Command Timeout period has a  fixed value of 64 SDMMC_CK clock  periods.
: SDMMC1_STAR_DTIMEOUT? ( --  1|0 ) 3 bit SDMMC1_STAR bit@ ; \ SDMMC1_STAR_DTIMEOUT, Data timeout. Interrupt flag is cleared  by writing corresponding interrupt clear bit in  SDMMC_ICR.
: SDMMC1_STAR_TXUNDERR? ( --  1|0 ) 4 bit SDMMC1_STAR bit@ ; \ SDMMC1_STAR_TXUNDERR, Transmit FIFO underrun error or IDMA  read transfer error. Interrupt flag is cleared by  writing corresponding interrupt clear bit in  SDMMC_ICR.
: SDMMC1_STAR_RXOVERR? ( --  1|0 ) 5 bit SDMMC1_STAR bit@ ; \ SDMMC1_STAR_RXOVERR, Received FIFO overrun error or IDMA  write transfer error. Interrupt flag is cleared by  writing corresponding interrupt clear bit in  SDMMC_ICR.
: SDMMC1_STAR_CMDREND? ( --  1|0 ) 6 bit SDMMC1_STAR bit@ ; \ SDMMC1_STAR_CMDREND, Command response received CRC check  passed, or no CRC. Interrupt flag is cleared by  writing corresponding interrupt clear bit in  SDMMC_ICR.
: SDMMC1_STAR_CMDSENT? ( --  1|0 ) 7 bit SDMMC1_STAR bit@ ; \ SDMMC1_STAR_CMDSENT, Command sent no response required.  Interrupt flag is cleared by writing corresponding  interrupt clear bit in SDMMC_ICR.
: SDMMC1_STAR_DATAEND? ( --  1|0 ) 8 bit SDMMC1_STAR bit@ ; \ SDMMC1_STAR_DATAEND, Data transfer ended correctly. data  counter, DATACOUNT is zero and no errors occur.  Interrupt flag is cleared by writing corresponding  interrupt clear bit in SDMMC_ICR.
: SDMMC1_STAR_DHOLD? ( --  1|0 ) 9 bit SDMMC1_STAR bit@ ; \ SDMMC1_STAR_DHOLD, Data transfer Hold. Interrupt flag is  cleared by writing corresponding interrupt clear bit  in SDMMC_ICR.
: SDMMC1_STAR_DBCKEND? ( --  1|0 ) 10 bit SDMMC1_STAR bit@ ; \ SDMMC1_STAR_DBCKEND, Data block sent/received. CRC check  passed and DPSM moves to the READWAIT state.  Interrupt flag is cleared by writing corresponding  interrupt clear bit in SDMMC_ICR.
: SDMMC1_STAR_DABORT? ( --  1|0 ) 11 bit SDMMC1_STAR bit@ ; \ SDMMC1_STAR_DABORT, Data transfer aborted by CMD12.  Interrupt flag is cleared by writing corresponding  interrupt clear bit in SDMMC_ICR.
: SDMMC1_STAR_DPSMACT? ( --  1|0 ) 12 bit SDMMC1_STAR bit@ ; \ SDMMC1_STAR_DPSMACT, Data path state machine active, i.e. not  in Idle state. This is a hardware status flag only,  does not generate an interrupt.
: SDMMC1_STAR_CPSMACT? ( --  1|0 ) 13 bit SDMMC1_STAR bit@ ; \ SDMMC1_STAR_CPSMACT, Command path state machine active, i.e.  not in Idle state. This is a hardware status flag  only, does not generate an interrupt.
: SDMMC1_STAR_TXFIFOHE? ( --  1|0 ) 14 bit SDMMC1_STAR bit@ ; \ SDMMC1_STAR_TXFIFOHE, Transmit FIFO half empty At least half  the number of words can be written into the FIFO.  This bit is cleared when the FIFO becomes half+1  full.
: SDMMC1_STAR_RXFIFOHF? ( --  1|0 ) 15 bit SDMMC1_STAR bit@ ; \ SDMMC1_STAR_RXFIFOHF, Receive FIFO half full There are at  least half the number of words in the FIFO. This bit  is cleared when the FIFO becomes half+1  empty.
: SDMMC1_STAR_TXFIFOF? ( --  1|0 ) 16 bit SDMMC1_STAR bit@ ; \ SDMMC1_STAR_TXFIFOF, Transmit FIFO full This is a hardware  status flag only, does not generate an interrupt.  This bit is cleared when one FIFO location becomes  empty.
: SDMMC1_STAR_RXFIFOF? ( --  1|0 ) 17 bit SDMMC1_STAR bit@ ; \ SDMMC1_STAR_RXFIFOF, Receive FIFO full This bit is cleared  when one FIFO location becomes empty.
: SDMMC1_STAR_TXFIFOE? ( --  1|0 ) 18 bit SDMMC1_STAR bit@ ; \ SDMMC1_STAR_TXFIFOE, Transmit FIFO empty This bit is cleared  when one FIFO location becomes full.
: SDMMC1_STAR_RXFIFOE? ( --  1|0 ) 19 bit SDMMC1_STAR bit@ ; \ SDMMC1_STAR_RXFIFOE, Receive FIFO empty This is a hardware  status flag only, does not generate an interrupt.  This bit is cleared when one FIFO location becomes  full.
: SDMMC1_STAR_BUSYD0? ( --  1|0 ) 20 bit SDMMC1_STAR bit@ ; \ SDMMC1_STAR_BUSYD0, Inverted value of SDMMC_D0 line Busy,  sampled at the end of a CMD response and a second  time 2 SDMMC_CK cycles after the CMD response. This  bit is reset to not busy when the SDMMCD0 line  changes from busy to not busy. This bit does not  signal busy due to data transfer. This is a hardware  status flag only, it does not generate an  interrupt.
: SDMMC1_STAR_BUSYD0END? ( --  1|0 ) 21 bit SDMMC1_STAR bit@ ; \ SDMMC1_STAR_BUSYD0END, end of SDMMC_D0 Busy following a CMD  response detected. This indicates only end of busy  following a CMD response. This bit does not signal  busy due to data transfer. Interrupt flag is cleared  by writing corresponding interrupt clear bit in  SDMMC_ICR.
: SDMMC1_STAR_SDIOIT? ( --  1|0 ) 22 bit SDMMC1_STAR bit@ ; \ SDMMC1_STAR_SDIOIT, SDIO interrupt received. Interrupt flag  is cleared by writing corresponding interrupt clear  bit in SDMMC_ICR.
: SDMMC1_STAR_ACKFAIL? ( --  1|0 ) 23 bit SDMMC1_STAR bit@ ; \ SDMMC1_STAR_ACKFAIL, Boot acknowledgment received boot  acknowledgment check fail. Interrupt flag is cleared  by writing corresponding interrupt clear bit in  SDMMC_ICR.
: SDMMC1_STAR_ACKTIMEOUT? ( --  1|0 ) 24 bit SDMMC1_STAR bit@ ; \ SDMMC1_STAR_ACKTIMEOUT, Boot acknowledgment timeout. Interrupt  flag is cleared by writing corresponding interrupt  clear bit in SDMMC_ICR.
: SDMMC1_STAR_VSWEND? ( --  1|0 ) 25 bit SDMMC1_STAR bit@ ; \ SDMMC1_STAR_VSWEND, Voltage switch critical timing section  completion. Interrupt flag is cleared by writing  corresponding interrupt clear bit in  SDMMC_ICR.
: SDMMC1_STAR_CKSTOP? ( --  1|0 ) 26 bit SDMMC1_STAR bit@ ; \ SDMMC1_STAR_CKSTOP, SDMMC_CK stopped in Voltage switch  procedure. Interrupt flag is cleared by writing  corresponding interrupt clear bit in  SDMMC_ICR.
: SDMMC1_STAR_IDMATE? ( --  1|0 ) 27 bit SDMMC1_STAR bit@ ; \ SDMMC1_STAR_IDMATE, IDMA transfer error. Interrupt flag is  cleared by writing corresponding interrupt clear bit  in SDMMC_ICR.
: SDMMC1_STAR_IDMABTC? ( --  1|0 ) 28 bit SDMMC1_STAR bit@ ; \ SDMMC1_STAR_IDMABTC, IDMA buffer transfer complete. interrupt  flag is cleared by writing corresponding interrupt  clear bit in SDMMC_ICR.

\ SDMMC1_ICR (read-write) Reset:0x00000000
: SDMMC1_ICR_CCRCFAILC ( -- x addr ) 0 bit SDMMC1_ICR ; \ SDMMC1_ICR_CCRCFAILC, CCRCFAIL flag clear bit Set by software  to clear the CCRCFAIL flag.
: SDMMC1_ICR_DCRCFAILC ( -- x addr ) 1 bit SDMMC1_ICR ; \ SDMMC1_ICR_DCRCFAILC, DCRCFAIL flag clear bit Set by software  to clear the DCRCFAIL flag.
: SDMMC1_ICR_CTIMEOUTC ( -- x addr ) 2 bit SDMMC1_ICR ; \ SDMMC1_ICR_CTIMEOUTC, CTIMEOUT flag clear bit Set by software  to clear the CTIMEOUT flag.
: SDMMC1_ICR_DTIMEOUTC ( -- x addr ) 3 bit SDMMC1_ICR ; \ SDMMC1_ICR_DTIMEOUTC, DTIMEOUT flag clear bit Set by software  to clear the DTIMEOUT flag.
: SDMMC1_ICR_TXUNDERRC ( -- x addr ) 4 bit SDMMC1_ICR ; \ SDMMC1_ICR_TXUNDERRC, TXUNDERR flag clear bit Set by software  to clear TXUNDERR flag.
: SDMMC1_ICR_RXOVERRC ( -- x addr ) 5 bit SDMMC1_ICR ; \ SDMMC1_ICR_RXOVERRC, RXOVERR flag clear bit Set by software  to clear the RXOVERR flag.
: SDMMC1_ICR_CMDRENDC ( -- x addr ) 6 bit SDMMC1_ICR ; \ SDMMC1_ICR_CMDRENDC, CMDREND flag clear bit Set by software  to clear the CMDREND flag.
: SDMMC1_ICR_CMDSENTC ( -- x addr ) 7 bit SDMMC1_ICR ; \ SDMMC1_ICR_CMDSENTC, CMDSENT flag clear bit Set by software  to clear the CMDSENT flag.
: SDMMC1_ICR_DATAENDC ( -- x addr ) 8 bit SDMMC1_ICR ; \ SDMMC1_ICR_DATAENDC, DATAEND flag clear bit Set by software  to clear the DATAEND flag.
: SDMMC1_ICR_DHOLDC ( -- x addr ) 9 bit SDMMC1_ICR ; \ SDMMC1_ICR_DHOLDC, DHOLD flag clear bit Set by software to  clear the DHOLD flag.
: SDMMC1_ICR_DBCKENDC ( -- x addr ) 10 bit SDMMC1_ICR ; \ SDMMC1_ICR_DBCKENDC, DBCKEND flag clear bit Set by software  to clear the DBCKEND flag.
: SDMMC1_ICR_DABORTC ( -- x addr ) 11 bit SDMMC1_ICR ; \ SDMMC1_ICR_DABORTC, DABORT flag clear bit Set by software to  clear the DABORT flag.
: SDMMC1_ICR_BUSYD0ENDC ( -- x addr ) 21 bit SDMMC1_ICR ; \ SDMMC1_ICR_BUSYD0ENDC, BUSYD0END flag clear bit Set by software  to clear the BUSYD0END flag.
: SDMMC1_ICR_SDIOITC ( -- x addr ) 22 bit SDMMC1_ICR ; \ SDMMC1_ICR_SDIOITC, SDIOIT flag clear bit Set by software to  clear the SDIOIT flag.
: SDMMC1_ICR_ACKFAILC ( -- x addr ) 23 bit SDMMC1_ICR ; \ SDMMC1_ICR_ACKFAILC, ACKFAIL flag clear bit Set by software  to clear the ACKFAIL flag.
: SDMMC1_ICR_ACKTIMEOUTC ( -- x addr ) 24 bit SDMMC1_ICR ; \ SDMMC1_ICR_ACKTIMEOUTC, ACKTIMEOUT flag clear bit Set by  software to clear the ACKTIMEOUT flag.
: SDMMC1_ICR_VSWENDC ( -- x addr ) 25 bit SDMMC1_ICR ; \ SDMMC1_ICR_VSWENDC, VSWEND flag clear bit Set by software to  clear the VSWEND flag.
: SDMMC1_ICR_CKSTOPC ( -- x addr ) 26 bit SDMMC1_ICR ; \ SDMMC1_ICR_CKSTOPC, CKSTOP flag clear bit Set by software to  clear the CKSTOP flag.
: SDMMC1_ICR_IDMATEC ( -- x addr ) 27 bit SDMMC1_ICR ; \ SDMMC1_ICR_IDMATEC, IDMA transfer error clear bit Set by  software to clear the IDMATE flag.
: SDMMC1_ICR_IDMABTCC ( -- x addr ) 28 bit SDMMC1_ICR ; \ SDMMC1_ICR_IDMABTCC, IDMA buffer transfer complete clear bit  Set by software to clear the IDMABTC  flag.

\ SDMMC1_MASKR (read-write) Reset:0x00000000
: SDMMC1_MASKR_CCRCFAILIE ( -- x addr ) 0 bit SDMMC1_MASKR ; \ SDMMC1_MASKR_CCRCFAILIE, Command CRC fail interrupt enable Set  and cleared by software to enable/disable interrupt  caused by command CRC failure.
: SDMMC1_MASKR_DCRCFAILIE ( -- x addr ) 1 bit SDMMC1_MASKR ; \ SDMMC1_MASKR_DCRCFAILIE, Data CRC fail interrupt enable Set and  cleared by software to enable/disable interrupt  caused by data CRC failure.
: SDMMC1_MASKR_CTIMEOUTIE ( -- x addr ) 2 bit SDMMC1_MASKR ; \ SDMMC1_MASKR_CTIMEOUTIE, Command timeout interrupt enable Set and  cleared by software to enable/disable interrupt  caused by command timeout.
: SDMMC1_MASKR_DTIMEOUTIE ( -- x addr ) 3 bit SDMMC1_MASKR ; \ SDMMC1_MASKR_DTIMEOUTIE, Data timeout interrupt enable Set and  cleared by software to enable/disable interrupt  caused by data timeout.
: SDMMC1_MASKR_TXUNDERRIE ( -- x addr ) 4 bit SDMMC1_MASKR ; \ SDMMC1_MASKR_TXUNDERRIE, Tx FIFO underrun error interrupt enable  Set and cleared by software to enable/disable  interrupt caused by Tx FIFO underrun  error.
: SDMMC1_MASKR_RXOVERRIE ( -- x addr ) 5 bit SDMMC1_MASKR ; \ SDMMC1_MASKR_RXOVERRIE, Rx FIFO overrun error interrupt enable  Set and cleared by software to enable/disable  interrupt caused by Rx FIFO overrun  error.
: SDMMC1_MASKR_CMDRENDIE ( -- x addr ) 6 bit SDMMC1_MASKR ; \ SDMMC1_MASKR_CMDRENDIE, Command response received interrupt  enable Set and cleared by software to enable/disable  interrupt caused by receiving command  response.
: SDMMC1_MASKR_CMDSENTIE ( -- x addr ) 7 bit SDMMC1_MASKR ; \ SDMMC1_MASKR_CMDSENTIE, Command sent interrupt enable Set and  cleared by software to enable/disable interrupt  caused by sending command.
: SDMMC1_MASKR_DATAENDIE ( -- x addr ) 8 bit SDMMC1_MASKR ; \ SDMMC1_MASKR_DATAENDIE, Data end interrupt enable Set and  cleared by software to enable/disable interrupt  caused by data end.
: SDMMC1_MASKR_DHOLDIE ( -- x addr ) 9 bit SDMMC1_MASKR ; \ SDMMC1_MASKR_DHOLDIE, Data hold interrupt enable Set and  cleared by software to enable/disable the interrupt  generated when sending new data is hold in the DPSM  Wait_S state.
: SDMMC1_MASKR_DBCKENDIE ( -- x addr ) 10 bit SDMMC1_MASKR ; \ SDMMC1_MASKR_DBCKENDIE, Data block end interrupt enable Set and  cleared by software to enable/disable interrupt  caused by data block end.
: SDMMC1_MASKR_DABORTIE ( -- x addr ) 11 bit SDMMC1_MASKR ; \ SDMMC1_MASKR_DABORTIE, Data transfer aborted interrupt enable  Set and cleared by software to enable/disable  interrupt caused by a data transfer being  aborted.
: SDMMC1_MASKR_TXFIFOHEIE ( -- x addr ) 14 bit SDMMC1_MASKR ; \ SDMMC1_MASKR_TXFIFOHEIE, Tx FIFO half empty interrupt enable Set  and cleared by software to enable/disable interrupt  caused by Tx FIFO half empty.
: SDMMC1_MASKR_RXFIFOHFIE ( -- x addr ) 15 bit SDMMC1_MASKR ; \ SDMMC1_MASKR_RXFIFOHFIE, Rx FIFO half full interrupt enable Set  and cleared by software to enable/disable interrupt  caused by Rx FIFO half full.
: SDMMC1_MASKR_RXFIFOFIE ( -- x addr ) 17 bit SDMMC1_MASKR ; \ SDMMC1_MASKR_RXFIFOFIE, Rx FIFO full interrupt enable Set and  cleared by software to enable/disable interrupt  caused by Rx FIFO full.
: SDMMC1_MASKR_TXFIFOEIE ( -- x addr ) 18 bit SDMMC1_MASKR ; \ SDMMC1_MASKR_TXFIFOEIE, Tx FIFO empty interrupt enable Set and  cleared by software to enable/disable interrupt  caused by Tx FIFO empty.
: SDMMC1_MASKR_BUSYD0ENDIE ( -- x addr ) 21 bit SDMMC1_MASKR ; \ SDMMC1_MASKR_BUSYD0ENDIE, BUSYD0END interrupt enable Set and  cleared by software to enable/disable the interrupt  generated when SDMMC_D0 signal changes from busy to  NOT busy following a CMD response.
: SDMMC1_MASKR_SDIOITIE ( -- x addr ) 22 bit SDMMC1_MASKR ; \ SDMMC1_MASKR_SDIOITIE, SDIO mode interrupt received interrupt  enable Set and cleared by software to enable/disable  the interrupt generated when receiving the SDIO mode  interrupt.
: SDMMC1_MASKR_ACKFAILIE ( -- x addr ) 23 bit SDMMC1_MASKR ; \ SDMMC1_MASKR_ACKFAILIE, Acknowledgment Fail interrupt enable Set  and cleared by software to enable/disable interrupt  caused by acknowledgment Fail.
: SDMMC1_MASKR_ACKTIMEOUTIE ( -- x addr ) 24 bit SDMMC1_MASKR ; \ SDMMC1_MASKR_ACKTIMEOUTIE, Acknowledgment timeout interrupt enable  Set and cleared by software to enable/disable  interrupt caused by acknowledgment  timeout.
: SDMMC1_MASKR_VSWENDIE ( -- x addr ) 25 bit SDMMC1_MASKR ; \ SDMMC1_MASKR_VSWENDIE, Voltage switch critical timing section  completion interrupt enable Set and cleared by  software to enable/disable the interrupt generated  when voltage switch critical timing section  completion.
: SDMMC1_MASKR_CKSTOPIE ( -- x addr ) 26 bit SDMMC1_MASKR ; \ SDMMC1_MASKR_CKSTOPIE, Voltage Switch clock stopped interrupt  enable Set and cleared by software to enable/disable  interrupt caused by Voltage Switch clock  stopped.
: SDMMC1_MASKR_IDMABTCIE ( -- x addr ) 28 bit SDMMC1_MASKR ; \ SDMMC1_MASKR_IDMABTCIE, IDMA buffer transfer complete interrupt  enable Set and cleared by software to enable/disable  the interrupt generated when the IDMA has transferred  all data belonging to a memory buffer.

\ SDMMC1_ACKTIMER (read-write) Reset:0x00000000
: SDMMC1_ACKTIMER_ACKTIME ( %bbbbbbbbbbbbbbbbbbbbbbbbb -- x addr ) SDMMC1_ACKTIMER ; \ SDMMC1_ACKTIMER_ACKTIME, Boot acknowledgment timeout period This  bit can only be written by firmware when CPSM is  disabled CPSMEN = 0. Boot acknowledgment timeout  period expressed in card bus clock  periods.

\ SDMMC1_IDMACTRLR (read-write) Reset:0x00000000
: SDMMC1_IDMACTRLR_IDMAEN ( -- x addr ) 0 bit SDMMC1_IDMACTRLR ; \ SDMMC1_IDMACTRLR_IDMAEN, IDMA enable This bit can only be written  by firmware when DPSM is inactive DPSMACT =  0.
: SDMMC1_IDMACTRLR_IDMABMODE ( -- x addr ) 1 bit SDMMC1_IDMACTRLR ; \ SDMMC1_IDMACTRLR_IDMABMODE, Buffer mode selection. This bit can only  be written by firmware when DPSM is inactive DPSMACT  = 0.
: SDMMC1_IDMACTRLR_IDMABACT ( -- x addr ) 2 bit SDMMC1_IDMACTRLR ; \ SDMMC1_IDMACTRLR_IDMABACT, Double buffer mode active buffer  indication This bit can only be written by firmware  when DPSM is inactive DPSMACT = 0. When IDMA is  enabled this bit is toggled by  hardware.

\ SDMMC1_IDMABSIZER (read-write) Reset:0x00000000
: SDMMC1_IDMABSIZER_IDMABNDT ( %bbbbbbbb -- x addr ) 5 lshift SDMMC1_IDMABSIZER ; \ SDMMC1_IDMABSIZER_IDMABNDT, Number of transfers per buffer. This  8-bit value shall be multiplied by 8 to get the size  of the buffer in 32-bit words and by 32 to get the  size of the buffer in bytes. Example: IDMABNDT =  $01: buffer size = 8 words = 32 bytes. These bits  can only be written by firmware when DPSM is inactive  DPSMACT = 0.

\ SDMMC1_IDMABASE0R (read-write) Reset:0x00000000
: SDMMC1_IDMABASE0R_IDMABASE0 ( %bbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbb -- x addr ) SDMMC1_IDMABASE0R ; \ SDMMC1_IDMABASE0R_IDMABASE0, Buffer 0 memory base address bits  [31:2], shall be word aligned bit [1:0] are always 0  and read only. This register can be written by  firmware when DPSM is inactive DPSMACT = 0, and can  dynamically be written by firmware when DPSM active  DPSMACT = 1 and memory buffer 0 is inactive  IDMABACT = 1.

\ SDMMC1_IDMABASE1R (read-write) Reset:0x00000000
: SDMMC1_IDMABASE1R_IDMABASE1 ( %bbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbb -- x addr ) SDMMC1_IDMABASE1R ; \ SDMMC1_IDMABASE1R_IDMABASE1, Buffer 1 memory base address, shall be  word aligned bit [1:0] are always 0 and read only.  This register can be written by firmware when DPSM is  inactive DPSMACT = 0, and can dynamically be  written by firmware when DPSM active DPSMACT = 1  and memory buffer 1 is inactive IDMABACT =  0.

\ SDMMC1_FIFOR (read-write) Reset:0x00000000
: SDMMC1_FIFOR_FIFODATA ( %bbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbb -- x addr ) SDMMC1_FIFOR ; \ SDMMC1_FIFOR_FIFODATA, Receive and transmit FIFO data This  register can only be read or written by firmware when  the DPSM is active DPSMACT=1. The FIFO data  occupies 16 entries of 32-bit words.

\ SDMMC1_VER (read-only) Reset:0x00000010
: SDMMC1_VER_MINREV? ( --  x ) SDMMC1_VER @ ; \ SDMMC1_VER_MINREV, IP minor revision number.
: SDMMC1_VER_MAJREV? ( --  x ) 4 lshift SDMMC1_VER @ ; \ SDMMC1_VER_MAJREV, IP major revision number.

\ SDMMC1_ID (read-only) Reset:0x00140022
: SDMMC1_ID_IP_ID? ( --  x ) SDMMC1_ID @ ; \ SDMMC1_ID_IP_ID, SDMMC IP identification.

\ SDMMC1_RESPCMDR (read-only) Reset:0xA3C5DD01
: SDMMC1_RESPCMDR_RESPCMD? ( --  x ) SDMMC1_RESPCMDR @ ; \ SDMMC1_RESPCMDR_RESPCMD, Response command index

\ resets for the SDMMC1
RCC $7C + constant RCC_AHB3RSTR
: RCC_AHB3RSTR_SDMMC1RST ( -- x addr ) 16 bit RCC_AHB3RSTR ;
