using System;
using System.Collections.Generic;
using Xunit;
using System.IO;

namespace HandlebarsDotNet.Test
{
    public class PartialTests
    {
        [Fact]
        public void BasicPartial()
        {
            string source = "Hello, {{>person}}!";

            var template = Handlebars.Compile(source);

            var data = new {
                name = "Marc"
            };

            var partialSource = "{{name}}";
            using(var reader = new StringReader(partialSource))
            {
                var partialTemplate = Handlebars.Compile(reader);
                Handlebars.RegisterTemplate("person", partialTemplate);
            }

            var result = template(data);
            Assert.Equal("Hello, Marc!", result);
        }
        
        [Fact]
        public void BasicPartialWithWhiteSpace()
        {
            string source = "Hello, {{> person }}!";

            var template = Handlebars.Compile(source);

            var data = new {
                name = "Marc"
            };

            var partialSource = "{{name}}";
            using(var reader = new StringReader(partialSource))
            {
                var partialTemplate = Handlebars.Compile(reader);
                Handlebars.RegisterTemplate("person", partialTemplate);
            }

            var result = template(data);
            Assert.Equal("Hello, Marc!", result);
        }

        [Fact]
        public void BasicStringOnlyPartial()
        {
            string source = "Hello, {{>person}}!";

            var template = Handlebars.Compile(source);

            var data = new {
                name = "Marc"
            };

            var partialSource = "{{name}}";
            Handlebars.RegisterTemplate("person", partialSource);

            var result = template(data);
            Assert.Equal("Hello, Marc!", result);
        }

        [Fact]
        public void BasicPartialWithContext()
        {
            string source = "Hello, {{>person leadDev}}!";

            var template = Handlebars.Compile(source);

            var data = new {
                leadDev = new {
                    name = "Marc"
                }
            };

            var partialSource = "{{name}}";
            using(var reader = new StringReader(partialSource))
            {
                var partialTemplate = Handlebars.Compile(reader);
                Handlebars.RegisterTemplate("person", partialTemplate);
            }

            var result = template(data);
            Assert.Equal("Hello, Marc!", result);
        }

        [Fact]
        public void BasicPartialWithStringParameter()
        {
            string source = "Hello, {{>person first='Pete'}}!";

            var template = Handlebars.Compile(source);

            var partialSource = "{{first}}";
            using (var reader = new StringReader(partialSource))
            {
                var partialTemplate = Handlebars.Compile(reader);
                Handlebars.RegisterTemplate("person", partialTemplate);
            }

            var result = template(null);
            Assert.Equal("Hello, Pete!", result);
        }

        [Fact]
        public void BasicPartialWithMultipleStringParameters()
        {
            string source = "Hello, {{>person first='Pete' last=\"Sampras\"}}!";

            var template = Handlebars.Compile(source);

            var partialSource = "{{first}} {{last}}";
            using (var reader = new StringReader(partialSource))
            {
                var partialTemplate = Handlebars.Compile(reader);
                Handlebars.RegisterTemplate("person", partialTemplate);
            }

            var result = template(null);
            Assert.Equal("Hello, Pete Sampras!", result);
        }

        [Fact]
        public void BasicPartialWithContextParameter()
        {
            string source = "Hello, {{>person first=leadDev.marc}}!";

            var template = Handlebars.Compile(source);

            var data = new
            {
                leadDev = new
                {
                    marc = new
                    {
                        name = "Marc"
                    }
                }
            };

            var partialSource = "{{first.name}}";
            using (var reader = new StringReader(partialSource))
            {
                var partialTemplate = Handlebars.Compile(reader);
                Handlebars.RegisterTemplate("person", partialTemplate);
            }

            var result = template(data);
            Assert.Equal("Hello, Marc!", result);
        }

        [Fact]
        public void BasicPartialWithContextAndStringParameters()
        {
            string source = "Hello, {{>person first=leadDev.marc last='Smith'}}!";

            var template = Handlebars.Compile(source);

            var data = new
            {
                leadDev = new
                {
                    marc = new
                    {
                        name = "Marc"
                    }
                }
            };

            var partialSource = "{{first.name}} {{last}}";
            using (var reader = new StringReader(partialSource))
            {
                var partialTemplate = Handlebars.Compile(reader);
                Handlebars.RegisterTemplate("person", partialTemplate);
            }

            var result = template(data);
            Assert.Equal("Hello, Marc Smith!", result);
        }

        [Fact]
        public void BasicPartialWithTypedParameters()
        {
            string source = "Hello, {{>person first=1 last=true}}!";

            var template = Handlebars.Compile(source);

            var partialSource = "{{first}} {{last}}";
            using (var reader = new StringReader(partialSource))
            {
                var partialTemplate = Handlebars.Compile(reader);
                Handlebars.RegisterTemplate("person", partialTemplate);
            }

            var result = template(null);
            Assert.Equal("Hello, 1 True!", result);
        }
   
        [Fact]
        public void BasicPartialWithSubExpressionParameters()
        {
            string source = "Hello, {{>person first=(_ first arg1=(_ \"value\")) last=(_ last)}}!";

            Handlebars.RegisterHelper("_", (output, context, arguments) =>
            {
                output.Write(arguments[0]!.ToString());

                if (arguments.Length > 1)
                {
                    var hash = (Dictionary<string, object>) arguments[1]!;
                    output.Write(hash["arg1"]);
                }
            });
            var template = Handlebars.Compile(source);

            var partialSource = "{{first}} {{last}}";
            using (var reader = new StringReader(partialSource))
            {
                var partialTemplate = Handlebars.Compile(reader);
                Handlebars.RegisterTemplate("person", partialTemplate);
            }

            var result = template(new { first = 1, last = true });
            Assert.Equal("Hello, 1value True!", result);
        }

        [Fact]
        public void BasicPartialWithStringParameterIncludingExpressionChars()
        {
            string source = "Hello, {{>person first='Pe ({~te~}) '}}!";

            var template = Handlebars.Compile(source);

            var partialSource = "{{first}}";
            using (var reader = new StringReader(partialSource))
            {
                var partialTemplate = Handlebars.Compile(reader);
                Handlebars.RegisterTemplate("person", partialTemplate);
            }

            var result = template(null);
            Assert.Equal("Hello, Pe ({~te~}) !", result);
        }

        [Fact]
        public void DynamicPartial()
        {
            string source = "Hello, {{> (partialNameHelper)}}!";

            Handlebars.RegisterHelper("partialNameHelper", (writer, context, args) =>
            {
                writer.WriteSafeString("partialName");
            });

            using (var reader = new StringReader("world"))
            {
                var partial = Handlebars.Compile(reader);
                Handlebars.RegisterTemplate("partialName", partial);
            }

            var template = Handlebars.Compile(source);
            var data = new { };
            var result = template(data);
            Assert.Equal("Hello, world!", result);
        }

        [Fact]
        public void DynamicPartialWithHelperArguments()
        {
            string source = "Hello, {{> (concat 'par' 'tial' item1='Na' item2='me')}}!";

            Handlebars.RegisterHelper("concat", (writer, context, args) =>
            {
                var hash = (Dictionary<string, object>) args[2]!;
                writer.WriteSafeString(string.Concat(args[0], args[1], hash["item1"], hash["item2"]));
            });

            using (var reader = new StringReader("world"))
            {
                var partial = Handlebars.Compile(reader);
                Handlebars.RegisterTemplate("partialName", partial);
            }

            var template = Handlebars.Compile(source);
            var data = new { };
            var result = template(data);
            Assert.Equal("Hello, world!", result);
        }

        [Fact]
        public void DynamicPartialWithContext()
        {
            var source = "Hello, {{> (lookup1 name) context }}!";

            Handlebars.RegisterHelper("lookup1", (output, context, arguments) =>
            {
                output.WriteSafeString(arguments[0]);
            });

            var template = Handlebars.Compile(source);

            using (var reader = new StringReader("{{first}} {{last}}"))
            {
                var partialTemplate = Handlebars.Compile(reader);
                Handlebars.RegisterTemplate("test", partialTemplate);
            }

            var data = new
            {
                name = "test",
                context = new
                {
                    first = "Marc",
                    last = "Smith"
                }
            };

            var result = template(data);
            Assert.Equal("Hello, Marc Smith!", result);
        }

        [Fact]
        public void DynamicPartialWithParameters()
        {
            var source = "Hello, {{> (lookup1 name) first='Marc' last='Smith' }}!";

            Handlebars.RegisterHelper("lookup1", (output, context, arguments) =>
            {
                output.WriteSafeString(arguments[0]);
            });

            var template = Handlebars.Compile(source);

            using (var reader = new StringReader("{{first}} {{last}}"))
            {
                var partialTemplate = Handlebars.Compile(reader);
                Handlebars.RegisterTemplate("test", partialTemplate);
            }

            var data = new
            {
                name = "test"
            };

            var result = template(data);
            Assert.Equal("Hello, Marc Smith!", result);
        }

        [Fact]
        public void SuperfluousWhitespace()
        {
            string source = "Hello, {{  >  person  }}!";

            var template = Handlebars.Compile(source);

            var data = new {
                name = "Marc"
            };

            var partialSource = "{{name}}";
            using(var reader = new StringReader(partialSource))
            {
                var partialTemplate = Handlebars.Compile(reader);
                Handlebars.RegisterTemplate("person", partialTemplate);
            }

            var result = template(data);
            Assert.Equal("Hello, Marc!", result);
        }

        [Fact]
        public void BasicPartialWithStringParametersAndImplicitContext()
        {
            string source = "Hello, {{>person lastName='Smith'}}!";

            var template = Handlebars.Compile(source);

            var data = new
            {
                firstName = "Marc",
                lastName = "Jones"
            };

            var partialSource = "{{firstName}} {{lastName}}";
            using (var reader = new StringReader(partialSource))
            {
                var partialTemplate = Handlebars.Compile(reader);
                Handlebars.RegisterTemplate("person", partialTemplate);
            }

            var result = template(data);
            Assert.Equal("Hello, Marc Smith!", result);
        }

        [Fact]
        public void BasicPartialWithEmptyParameterDoesNotFallback()
        {
            string source = "Hello, {{>person lastName=test}}!";

            var template = Handlebars.Compile(source);

            var data = new
            {
                firstName = "Marc",
                lastName = "Jones"
            };

            var partialSource = "{{firstName}} {{lastName}}";
            using (var reader = new StringReader(partialSource))
            {
                var partialTemplate = Handlebars.Compile(reader);
                Handlebars.RegisterTemplate("person", partialTemplate);
            }

            var result = template(data);
            Assert.Equal("Hello, Marc !", result);
        }

        [Fact]
        public void BasicPartialWithIncompleteChildContextDoesNotFallback()
        {
            string source = "Hello, {{>person leadDev}}!";

            var template = Handlebars.Compile(source);

            var data = new
            {
                firstName = "Pete",
                lastName = "Jones",
                leadDev = new
                {
                    firstName = "Marc"
                }
            };

            var partialSource = "{{firstName}} {{lastName}}";
            using (var reader = new StringReader(partialSource))
            {
                var partialTemplate = Handlebars.Compile(reader);
                Handlebars.RegisterTemplate("person", partialTemplate);
            }

            var result = template(data);
            Assert.Equal("Hello, Marc !", result);
        }

        [Fact]
        public void BasicPartialWithCustomBlockHelper()
        {
            string source = "Hello, {{>person title='Mr.'}}!";

            var template = Handlebars.Compile(source);

            var data = new
            {
                firstName = "Pete",
                lastName = "Jones",
            };

            Handlebars.RegisterHelper("block", (writer, options, context, parameters) =>
                options.Template(writer, context));

            var partialSource = "{{#block}}{{title}} {{firstName}} {{lastName}}{{/block}}";
            using (var reader = new StringReader(partialSource))
            {
                var partialTemplate = Handlebars.Compile(reader);
                Handlebars.RegisterTemplate("person", partialTemplate);
            }

            var result = template(data);
            Assert.Equal("Hello, Mr. Pete Jones!", result);
        }

        [Fact]
        public void BasicBlockPartial()
        {
            string source = "Hello, {{#>person1}}friend{{/person1}}!";

            var handlebars = Handlebars.Create();
            var template = handlebars.Compile(source);

            var data = new {
                firstName = "Pete",
                lastName = "Jones"
            };

            var result1 = template(data);
            Assert.Equal ("Hello, friend!", result1);

            var partialSource = "{{firstName}} {{lastName}}";
            using (var reader = new StringReader(partialSource)) {
                var partialTemplate = handlebars.Compile(reader);
                handlebars.RegisterTemplate("person1", partialTemplate);
            }

            var result2 = template(data);
            Assert.Equal("Hello, Pete Jones!", result2);
        }
        
        [Fact]
        public void BasicBlockPartialWithWhitespace()
        {
            string source = "Hello, {{#> person1 }}friend{{/person1}}!";

            var handlebars = Handlebars.Create();
            var template = handlebars.Compile(source);

            var data = new {
                firstName = "Pete",
                lastName = "Jones"
            };

            var result1 = template(data);
            Assert.Equal ("Hello, friend!", result1);

            var partialSource = "{{firstName}} {{lastName}}";
            using (var reader = new StringReader(partialSource)) {
                var partialTemplate = handlebars.Compile(reader);
                handlebars.RegisterTemplate("person1", partialTemplate);
            }

            var result2 = template(data);
            Assert.Equal("Hello, Pete Jones!", result2);
        }

        [Fact]
        public void BasicBlockPartialWithArgument()
        {
            string source = "Hello, {{#>person2 arg='Todd'}}friend{{/person2}}!";

            var handlebars = Handlebars.Create();
            var template = handlebars.Compile (source);

            var data = new {
                firstName = "Pete",
                lastName = "Jones"
            };

            var result1 = template (data);
            Assert.Equal ("Hello, friend!", result1);

            var partialSource = "{{arg}}";
            using (var reader = new StringReader (partialSource)) {
                var partialTemplate = handlebars.Compile (reader);
                handlebars.RegisterTemplate ("person2", partialTemplate);
            }

            var result2 = template (data);
            Assert.Equal ("Hello, Todd!", result2);
        }
        
        [Fact]
        public void BasicBlockPartialWithArgumentAndWhitespace()
        {
            string source = "Hello, {{#> person2 arg='Todd'}}friend{{/person2}}!";

            var handlebars = Handlebars.Create();
            var template = handlebars.Compile (source);

            var data = new {
                firstName = "Pete",
                lastName = "Jones"
            };

            var result1 = template (data);
            Assert.Equal ("Hello, friend!", result1);

            var partialSource = "{{arg}}";
            using (var reader = new StringReader (partialSource)) {
                var partialTemplate = handlebars.Compile (reader);
                handlebars.RegisterTemplate ("person2", partialTemplate);
            }

            var result2 = template (data);
            Assert.Equal ("Hello, Todd!", result2);
        }

        [Fact]
        public void BlockPartialWithSpecialNamedPartial()
        {
            string source = "Well, {{#>myPartial}}some test{{/myPartial}} !";

            var template = Handlebars.Compile(source);

            var partialSource = "this is {{> @partial-block }} content";
            using (var reader = new StringReader(partialSource)) {
                var partialTemplate = Handlebars.Compile(reader);
                Handlebars.RegisterTemplate("myPartial", partialTemplate);
            }

            var data = new { };
            var result = template(data);

            Assert.Equal("Well, this is some test content !", result);
        }

        [Fact]
        public void BlockPartialWithNestedSpecialNamedPartial()
        {
            string source = "Well, {{#>partial1}}some test{{/partial1}} !";

            var template = Handlebars.Compile(source);

            var partialSource1 = "this is {{> @partial-block }} content {{#>partial2}}works{{/partial2}} {{lastName}}";
            using (var reader = new StringReader(partialSource1))
            {
                var partialTemplate = Handlebars.Compile(reader);
                Handlebars.RegisterTemplate("partial1", partialTemplate);
            }

            var partialSource2 = "that {{> @partial-block}} great {{firstName}}";
            using (var reader = new StringReader(partialSource2))
            {
                var partialTemplate = Handlebars.Compile(reader);
                Handlebars.RegisterTemplate("partial2", partialTemplate);
            }

            var data = new {
                firstName = "Pete",
                lastName = "Jones"
            };
            var result = template(data);

            Assert.Equal("Well, this is some test content that works great Pete Jones !", result);
        }

        [Fact]
        public void BlockPartialWithNestedSpecialNamedPartial2()
        {
            string source = "A {{#>partial1}} B {{#>partial2}} {{VarC}} {{/partial2}} D {{/partial1}} E";

            var template = Handlebars.Compile(source);

            var partialSource1 = "1 {{> @partial-block }} 2";
            using (var reader = new StringReader(partialSource1))
            {
                var partialTemplate = Handlebars.Compile(reader);
                Handlebars.RegisterTemplate("partial1", partialTemplate);
            }

            var partialSource2 = "3 {{> @partial-block }} 4";
            using (var reader = new StringReader(partialSource2))
            {
                var partialTemplate = Handlebars.Compile(reader);
                Handlebars.RegisterTemplate("partial2", partialTemplate);
            }

            var data = new { VarC = "C" };
            var result = template(data);

            Assert.Equal("A 1  B 3  C  4 D  2 E", result);
        }

        [Fact]
        public void RecursionUnboundedBlockPartialWithSpecialNamedPartial()
        {
            string source = "{{#>myPartial}}{{>myPartial}}{{/myPartial}}";

            var template = Handlebars.Compile(source);

            var partialSource = "{{> @partial-block }}";
            using (var reader = new StringReader(partialSource))
            {
                var partialTemplate = Handlebars.Compile(reader);
                Handlebars.RegisterTemplate("myPartial", partialTemplate);
            }

            string Result() => template(null);
            var ex = Assert.Throws<HandlebarsRuntimeException>(Result);
            Assert.Equal("Runtime error while rendering partial 'myPartial', see inner exception for more information", ex.Message);
            ex = Assert.IsType<HandlebarsRuntimeException>(ex.InnerException);
            Assert.Equal("Runtime error while rendering partial 'myPartial', see inner exception for more information", ex.Message);
            ex = Assert.IsType<HandlebarsRuntimeException>(ex.InnerException);
            Assert.StartsWith("Referenced partial name '@partial-block' could not be resolved", ex.Message);
            Assert.Null(ex.InnerException);
        }

        [Fact]
        public void TemplateWithSpecialNamedPartial()
        {
            string source = "Single template referencing {{> @partial-block }} should throw runtime exception";

            var template = Handlebars.Compile(source);

            var data = new {};

            var ex = Assert.Throws<HandlebarsRuntimeException>(() => template(data));
            Assert.StartsWith("Referenced partial name '@partial-block' could not be resolved", ex.Message);
        }

        public class TestMissingPartialTemplateHandler : IMissingPartialTemplateHandler
        {
            public void Handle(ICompiledHandlebarsConfiguration configuration, string partialName, in EncodedTextWriter textWriter)
            {
                textWriter.Write($"Partial Not Found: {partialName}");
            }
        }

        [Fact]
        public void MissingPartialTemplateHandler()
        {
            var source = "Missing template should not throw exception: {{> missing }}";

            var handlebars = Handlebars.Create(new HandlebarsConfiguration
            {
                MissingPartialTemplateHandler = new TestMissingPartialTemplateHandler()
            });

            var template = handlebars.Compile(source);
            var data = new { };
            var result = template(data);

            Assert.Equal("Missing template should not throw exception: Partial Not Found: missing", result);
        }
        
        [Fact]
        public void SubExpressionPartial()
        {
            const string source = "Hello, {{> (partialNameHelper)}}!";
            
            var handlebars = Handlebars.Create();
            handlebars.RegisterHelper("partialNameHelper", (context, args) => "partialName");
            
            using (var reader = new StringReader("world"))
            {
                var partial = handlebars.Compile(reader);
                handlebars.RegisterTemplate("partialName", partial);
            }
            
            var template = handlebars.Compile(source);
            var data = new {};
            var result = template(data);
            Assert.Equal("Hello, world!", result);
        }

        [Fact]
        public void RecursionUnboundedPartial()
        {
            string source = "{{>list}}";

            var template = Handlebars.Compile(source);

            var partialSource = "{{>list}}";
            using (var reader = new StringReader(partialSource))
            {
                var partialTemplate = Handlebars.Compile(reader);
                Handlebars.RegisterTemplate("list", partialTemplate);
            }

            string Result() => template(null);
            var ex = Assert.Throws<HandlebarsRuntimeException>(Result);
            while (ex.InnerException != null)
                ex = Assert.IsType<HandlebarsRuntimeException>(ex.InnerException);
            Assert.Equal("Runtime error while rendering partial 'list', exceeded recursion depth limit of 100", ex.Message);
        }

        [Fact]
        public void RecursionBoundedToLimitPartial()
        {
            string source = "{{>list}}{{>list}}";

            var template = Handlebars.Compile(source);

            var partialSource = "x{{#each items}}{{#if items}}{{>list}}{{/if}}{{/each}}";
            using (var reader = new StringReader(partialSource))
            {
                var partialTemplate = Handlebars.Compile(reader);
                Handlebars.RegisterTemplate("list", partialTemplate);
            }

            var data = new Dictionary<string, object>();
            var items = data;
            for (var depth = 0; depth < Handlebars.Configuration.PartialRecursionDepthLimit; depth++)
            {
                var nestedItems = new Dictionary<string, object>();
                items.Add("items", new[] { nestedItems });
                items = nestedItems;
            }

            var result = template(data);
            Assert.Equal(new string('x', Handlebars.Configuration.PartialRecursionDepthLimit * 2), result);
        }

        [Fact]
        public void RecursionBoundedAboveLimitPartial()
        {
            string source = "{{>list}}";

            var template = Handlebars.Compile(source);

            var partialSource = "x{{#each items}}{{#if items}}{{>list}}{{/if}}{{/each}}";
            using (var reader = new StringReader(partialSource))
            {
                var partialTemplate = Handlebars.Compile(reader);
                Handlebars.RegisterTemplate("list", partialTemplate);
            }

            var data = new Dictionary<string, object>();
            var items = data;
            for (var depth = 0; depth < Handlebars.Configuration.PartialRecursionDepthLimit + 1; depth++)
            {
                var nestedItems = new Dictionary<string, object>();
                items.Add("items", new[] { nestedItems });
                items = nestedItems;
            }

            string Result() => template(data);
            var ex = Assert.Throws<HandlebarsRuntimeException>(Result);
            while (ex.InnerException != null)
                ex = Assert.IsType<HandlebarsRuntimeException>(ex.InnerException);
            Assert.Equal("Runtime error while rendering partial 'list', exceeded recursion depth limit of 100", ex.Message);
        }

        [Fact]
        public void NamedArgsInPartialInsideNestedEach()
        {
            var h = Handlebars.Create();
            h.RegisterTemplate("myPartial", "{{arg1}}-{{arg2}} ");
            var template = h.Compile(
                "{{#each items}}{{#each nested}}{{> myPartial arg1=value1 arg2=value2}}{{/each}}{{/each}}");
            var data = new
            {
                items = new[] { new { nested = new[] { new { value1 = "A", value2 = "B" }, new { value1 = "C", value2 = "D" } } } }
            };
            var result = template(data);
            Assert.Contains("A-B", result);
            Assert.Contains("C-D", result);
        }

        [Fact]
        public void ConditionalInPartialSeesPassedContext()
        {
            var h = Handlebars.Create();
            h.RegisterTemplate("LinkToCompany",
                "{{#if ClientCode}}IT EXISTS{{else}}IT IS NOT HERE{{/if}}");
            var template = h.Compile("{{> LinkToCompany Entity}}");
            var data = new { Entity = new { ClientCode = "TEST" } };
            Assert.Equal("IT EXISTS", template(data));
        }

        // Partial indentation: when {{> partial}} is indented with spaces/tabs on its own line,
        // every line of the rendered partial should be prefixed with that same indentation,
        // matching Handlebars.js behavior (spec section 20.12).
        [Fact]
        public void InlinePartialSpecExample()
        {
            var handlebars = Handlebars.Create();
            var source = "  {{> p}}";
            var partialSource = "line1\nline2";

            using (var reader = new StringReader(partialSource))
            {
                handlebars.RegisterTemplate("p", handlebars.Compile(reader));
            }

            var result = handlebars.Compile(source)(new { });

            Assert.Equal("  line1\n  line2", result);
        }

        [Fact]
        public void PartialIndentationWithMultiLinePartial()
        {
            var handlebars = Handlebars.Create();
            var source = "Start\n  {{> content}}\nEnd";
            var partialSource = "line1\nline2\nline3";

            using (var reader = new StringReader(partialSource))
            {
                handlebars.RegisterTemplate("content", handlebars.Compile(reader));
            }

            var result = handlebars.Compile(source)(new { });

            // TrimAfter strips the \n between the partial tag and "End", so the output is:
            //   "Start\n" + "  line1\n  line2\n  line3" + "End"
            Assert.Equal("Start\n  line1\n  line2\n  line3End", result);
        }

        [Fact]
        public void PartialIndentationWithTabCharacter()
        {
            var handlebars = Handlebars.Create();
            var source = "Start\n\t{{> content}}\nEnd";
            var partialSource = "line1\nline2";

            using (var reader = new StringReader(partialSource))
            {
                handlebars.RegisterTemplate("content", handlebars.Compile(reader));
            }

            var result = handlebars.Compile(source)(new { });

            Assert.Equal("Start\n\tline1\n\tline2End", result);
        }

        [Fact]
        public void PartialWithNoIndentationUnchanged()
        {
            var handlebars = Handlebars.Create();
            var source = "Hello\n{{> greeting}}\nBye";
            var partialSource = "World";

            using (var reader = new StringReader(partialSource))
            {
                handlebars.RegisterTemplate("greeting", handlebars.Compile(reader));
            }

            var result = handlebars.Compile(source)(new { });

            // Standalone with no indent: TrimAfter strips \nBye → Bye, no indent added.
            Assert.Equal("Hello\nWorldBye", result);
        }

        [Fact]
        public void PartialIndentationIsAppliedInsideBlock()
        {
            var handlebars = Handlebars.Create();
            var source = "<h2>Names</h2>\n{{#names}}\n  {{> user}}\n{{/names}}";
            var partialSource = "<strong>{{name}}</strong>";

            using (var reader = new StringReader(partialSource))
            {
                handlebars.RegisterTemplate("user", handlebars.Compile(reader));
            }

            var template = handlebars.Compile(source);
            var data = new
            {
                names = new[]
                {
                    new { name = "Karen" },
                    new { name = "Jon" }
                }
            };

            var result = template(data);

            // The standalone \n after {{> user}} is stripped; iterations are concatenated directly.
            Assert.Equal("<h2>Names</h2>\n  <strong>Karen</strong>  <strong>Jon</strong>", result);
        }

        [Fact]
        public void PartialWithCrLfLineEndingsPreservedVerbatim()
        {
            var handlebars = Handlebars.Create();
            var source = "  {{> p}}";
            var partialSource = "line1\r\nline2\r\nline3";  // Windows-style \r\n

            using (var reader = new StringReader(partialSource))
            {
                handlebars.RegisterTemplate("p", handlebars.Compile(reader));
            }

            var result = handlebars.Compile(source)(new { });

            // \r\n in the partial source is preserved verbatim; every line gets the indent (issue #661).
            Assert.Equal("  line1\r\n  line2\r\n  line3", result);
        }

        [Fact]
        public void MultiLinePartialIndentationInsideBlock()
        {
            var handlebars = Handlebars.Create();
            var source = "{{#items}}\n  {{> row}}\n{{/items}}";
            var partialSource = "- {{name}}\n  ({{desc}})";

            using (var reader = new StringReader(partialSource))
            {
                handlebars.RegisterTemplate("row", handlebars.Compile(reader));
            }

            var template = handlebars.Compile(source);
            var data = new
            {
                items = new[]
                {
                    new { name = "A", desc = "alpha" },
                    new { name = "B", desc = "beta" }
                }
            };

            var result = template(data);

            // Each 2-line partial gets "  " prepended to both lines.
            Assert.Equal("  - A\n    (alpha)  - B\n    (beta)", result);
        }

        // Indentation must not change escaping: an indented standalone partial escapes {{value}}
        // exactly like the same partial written without indentation (regression in 2.2.0, see #699).
        [Theory]
        [InlineData("registered", "  {{> p}}\n")]
        [InlineData("inline", "{{#*inline \"p\"}}<b>{{value}}</b>{{/inline}}\n  {{> p}}\n")]
        [InlineData("partial-block", "{{#> outer}}<b>{{value}}</b>{{/outer}}")]
        [InlineData("missing-partial-fallback", "{{#> outerMissing}}<b>{{value}}</b>{{/outerMissing}}")]
        [InlineData("nested", "  {{> wrapper}}\n")]
        public void IndentedPartialEscapesValues(string kind, string source)
        {
            var handlebars = Handlebars.Create();
            handlebars.RegisterTemplate("p", "<b>{{value}}</b>");
            handlebars.RegisterTemplate("outer", "  {{> @partial-block}}\n");
            // "missing" is not registered, so the indented call falls back to the partial block.
            handlebars.RegisterTemplate("outerMissing", "  {{> missing}}\n");
            handlebars.RegisterTemplate("wrapper", "{{> p}}");

            var result = handlebars.Compile(source)(new { value = "<i>&\"" });

            Assert.True(result.Contains("<b>&lt;i&gt;&amp;&quot;</b>"), $"{kind}: {result}");
        }

        [Fact]
        public void IndentedPartialMatchesUnindentedEscaping()
        {
            var handlebars = Handlebars.Create();
            handlebars.RegisterTemplate("p", "<b>{{value}}</b> {{{value}}}");
            var data = new { value = "<i>" };

            var indented = handlebars.Compile("  {{> p}}\n")(data);
            var unindented = handlebars.Compile("{{> p}}\n")(data);

            Assert.Equal("  <b>&lt;i&gt;</b> <i>", indented);
            Assert.Equal("<b>&lt;i&gt;</b> <i>", unindented);
        }

        [Fact]
        public void PartialIndentationKeepsValuesEscaped()
        {
            var handlebars = Handlebars.Create();
            handlebars.RegisterTemplate("p", "[{{v}}]");

            var result = handlebars.Compile("<div>\n    {{> p}}\n</div>")(new { v = "<b>&" });

            Assert.Equal("<div>\n    [&lt;b&gt;&amp;]</div>", result);
        }

        // Matches handlebars.js: the partial renders (and escapes) first, then every line is indented.
        [Fact]
        public void MultiLineIndentedPartialEscapesEveryLine()
        {
            var handlebars = Handlebars.Create();
            handlebars.RegisterTemplate("p", "[{{v}}]\n({{v}})");

            var result = handlebars.Compile("<div>\n    {{> p}}\n</div>")(new { v = "<b>&" });

            Assert.Equal("<div>\n    [&lt;b&gt;&amp;]\n    (&lt;b&gt;&amp;)</div>", result);
        }

        [Fact]
        public void IndentedPartialHonorsNoEscape()
        {
            var handlebars = Handlebars.Create(new HandlebarsConfiguration { NoEscape = true });
            handlebars.RegisterTemplate("p", "<b>{{value}}</b>");

            var result = handlebars.Compile("  {{> p}}\n")(new { value = "<i>" });

            Assert.Equal("  <b><i></b>", result);
        }
    }
}

