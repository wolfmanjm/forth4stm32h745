# Ruby script to convert input format to output format

def hex_to_decimal(hex_string)
        hex_string.to_i(16)
end

# set these
device = "RCC"
prefix = "r"

# Read the input file
input_file = 'STM32H750x.memmap-np.fs'
output_file = 'output.txt'

addr = 0
# Open the input file and read lines
File.open(input_file, 'r') do |file|
  # Open the output file to write the converted lines
  File.open(output_file, 'w') do |out_file|
  	out_file.puts "registers"
    file.each_line do |line|
      # Use regular expression to match the required parts of the line
      if match = line.match(/#{device}[0-9]* \$([0-9a-fA-F]+) \+ constant #{device}[0-9]*_(\w+).*\\ (.+)/)
        # Extract the register name and comment
        hexaddr = match[1]
        reg_name = match[2]
        comment = match[3]
        a = hex_to_decimal(hexaddr)
        if a != addr
        	out_file.puts "    drop $#{a.to_s(16)}"
        	addr = a
        end
        addr += 4

        # Write the formatted line to the output file
        out_file.puts "    reg _#{prefix}#{reg_name} (  )  \\ #{comment}"
      end
    end
  	out_file.puts "end-registers"
  end
end
