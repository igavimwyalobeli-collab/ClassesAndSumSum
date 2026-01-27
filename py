def draw_pattern():
   
    rows = [
        "  1",
        " 234",
        "56789",
        " 234",
        "   1"
    ]

   
    for row in rows:
        print(row)


draw_pattern()


def draw_pattern():
    num = 1

    # Top + middle part
    for i in range(3):
        print(" " * (2 - i), end="")
        for j in range(1 + i * 2):
            print(num, end="")
            num += 1
        print()

    # Bottom part
    num = 2
    for i in range(2):
        print(" " * (i + 1), end="")
        for j in range(3 - i * 2):
            print(num, end="")
            num += 1
        print()
        num = 1

draw_pattern()

/////////////////////////////////

class CustomSet:
    def __init__(self):
        self.data_set = set()
        self.data_tuple = None
        print(f"Initialized empty set: {self.data_set}")

    def generate(self, elements):
        self.data_set.update(elements)
        print(f"Generated set: {self.data_set}")

    def convert(self):
        self.data_tuple = tuple([item for item in self.data_set])

    def __str__(self):
        return (f"Set: {self.data_set}\n" +
                f"Tuple: {self.data_tuple if self.data_tuple else 'None (not converted yet)'}")

custom_set = CustomSet()
custom_set.generate([1, 2, 3, 4, 5])
custom_set.convert()
print(custom_set)





////////////////////////////////////////////

def fourth_root(value,  tolerance=1e-7):
    guess = value/4
    while abs(guess**4-value) > tolerance:
        guess = guess - (guess**4-value)/(4*value**3)
    return guess

ans = fourth_root(16)
print(f"answer {ans}")

/////////////////////////////////////

def filter_words_with_he(words):
    return tuple(word for word in words if word.endswith("he"))


words = ("the", "cat", "breathe", "bathe", "he", "she", "they", "tithe", "smile", "write", "ache", "inhale")
filtered_words = filter_words_with_he(words)
print(filtered_words)

/////////////////////////

def rabbit_fibonacci(target_rabbits):
    a, b, months = 1, 1, 2
    while b < target_rabbits:
        a, b = b, a + b
        months += 1
    return months


target = int(input("Enter the number of rabbits: "))
print(rabbit_fibonacci(target))

////////////////////////////////////////

collect long words into a tuple

def collect_long_words(words):
    long_words_list = []
    for word in words:
        if len(word) > 5:
            long_words_list.append(word)

    # convert list to tuple manually
    long_words = ()
    for word in long_words_list:
        long_words += (word,)
    return long_words

/////////////////////////////
bin->dec
def binary_to_decimal(b_str):
    decimal = 0
    power = 0
    for digit in b_str[::-1]: 
        if digit == '1':
            decimal += 2**power
        power += 1
    return decimal

/////////////////////////////////
dec->bin

def decimal_to_binary(num):
    if num == 0:
        return '0'

    binary_str = ''
    n = num
    while n > 0:
        remainder = n % 2
        binary_str = str(remainder) + binary_str  # prepend remainder
        n = n // 2
    return binary_str
