# WindowsPathEnvEnumerator

A utility class for enumerating individual paths within the Windows `PATH` environment variable. It correctly handles quotation marks and various edge cases, mirroring the behavior of the environment variable editor and `cmd` built into Windows.

In the Windows `PATH` environment variable editor GUI, if a path contains a semicolon (`;`), the system automatically encloses that entry in quotation marks when saving it to the environment variable. Unfortunately, most software handles `PATH` values ​​containing quotation marks poorly; such paths often go unrecognized because many applications simply split the string by semicolons. For instance, `cmd` can process these paths correctly, whereas PowerShell cannot.

For more unusual inputs—such as cases where text exists between semicolons but outside of quotation marks—the behavior becomes even more complex: the Windows `PATH` editor retains only the text enclosed within quotation marks, discarding any content appearing after a semicolon but before an opening quote, as well as content following a closing quote (up to the next semicolon). Any additional quotation marks found within these discarded segments are ignored. In contrast, `cmd` strips away paired quotation marks while keeping the entire entry, without discarding any other content.

This enumerator class supports three modes: `ParserMode.Simple` (splitting by semicolons), `ParserMode.EditorGui` (mimicking the Windows environment variable editor behavior), and `ParserMode.Cmd` (mimicking `cmd` behavior). See the examples below for specific details:

```
* Input:
"x;y"
* Simple:
"x
y"
* EditorGui:
x;y
* Cmd:
"x;y"
```

```
* Input:
ab;"cd";ef
* Simple:
ab
"cd"
ef
* EditorGui:
ab
cd
ef
* Cmd:
ab
"cd"
ef
```

```
* Input:
01;23"45;67"89
* Simple:
01
23"45
67"89
* EditorGui:
01
45;67
* Cmd:
01
23"45;67"89
```

```
* Input:
0"1"2"3;4"5;6";7"8;9
* Simple:
0"1"2"3
4"5
6"
7"8
9
* EditorGui:
1
5;6
8;9
* Cmd:
0"1"2"3;4"5
6";7"8
9
```

> [!NOTE]
>
> This project does not automatically strip quotation marks when using `Cmd` mode. Furthermore, in an actual `cmd` environment, if the final entry contains an unclosed (odd number of) quotation marks, it appears to be ignored. This implementation, however, retains such entries in the output; if you require an exact simulation of `cmd` behavior, you will need to implement additional logic to handle this.

## License

Unlicense (Public Domain)

## Example

see `Example.cs`.

```bash
dotnet run Example.cs
```
