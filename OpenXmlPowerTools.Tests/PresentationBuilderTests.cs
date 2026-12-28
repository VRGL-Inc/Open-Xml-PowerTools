// Copyright (c) Microsoft. All rights reserved.
// Licensed under the MIT license. See LICENSE file in the project root for full license information.

using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Packaging;
using System.Linq;
using System.Security.Cryptography;
using System.Xml.Linq;
using DocumentFormat.OpenXml.Packaging;
using OpenXmlPowerTools;
using Xunit;

#if !ELIDE_XUNIT_TESTS

namespace OxPt
{
    public class PbTests
    {
        [Fact]
        public void PB001_Formatting()
        {
            string name1 = "PB001-Input1.pptx";
            string name2 = "PB001-Input2.pptx";
            DirectoryInfo sourceDir = new DirectoryInfo("../../../../TestFiles/");
            FileInfo source1Pptx = new FileInfo(Path.Combine(sourceDir.FullName, name1));
            FileInfo source2Pptx = new FileInfo(Path.Combine(sourceDir.FullName, name2));

            List<SlideSource> sources = null;
            sources = new List<SlideSource>()
            {
                new SlideSource(new PmlDocument(source1Pptx.FullName), 1, true),
                new SlideSource(new PmlDocument(source2Pptx.FullName), 0, true),
            };
            var processedDestPptx = new FileInfo(Path.Combine(TestUtil.TempDir.FullName, "PB001-Formatting.pptx"));
            PresentationBuilder.BuildPresentation(sources, processedDestPptx.FullName);
        }

        [Fact]
        public void PB002_Formatting()
        {
            string name2 = "PB001-Input2.pptx";
            DirectoryInfo sourceDir = new DirectoryInfo("../../../../TestFiles/");
            FileInfo source2Pptx = new FileInfo(Path.Combine(sourceDir.FullName, name2));

            List<SlideSource> sources = null;
            sources = new List<SlideSource>()
            {
                new SlideSource(new PmlDocument(source2Pptx.FullName), 0, true),
            };
            var processedDestPptx = new FileInfo(Path.Combine(TestUtil.TempDir.FullName, "PB002-Formatting.pptx"));
            PresentationBuilder.BuildPresentation(sources, processedDestPptx.FullName);
        }

        [Fact]
        public void PB003_Formatting()
        {
            string name1 = "PB001-Input1.pptx";
            string name2 = "PB001-Input3.pptx";
            DirectoryInfo sourceDir = new DirectoryInfo("../../../../TestFiles/");
            FileInfo source1Pptx = new FileInfo(Path.Combine(sourceDir.FullName, name1));
            FileInfo source2Pptx = new FileInfo(Path.Combine(sourceDir.FullName, name2));

            List<SlideSource> sources = null;
            sources = new List<SlideSource>()
            {
                new SlideSource(new PmlDocument(source1Pptx.FullName), 1, true),
                new SlideSource(new PmlDocument(source2Pptx.FullName), 0, true),
            };
            var processedDestPptx = new FileInfo(Path.Combine(TestUtil.TempDir.FullName, "PB003-Formatting.pptx"));
            PresentationBuilder.BuildPresentation(sources, processedDestPptx.FullName);
        }

        [Fact]
        public void PB004_Formatting()
        {
            string name1 = "PB001-Input1.pptx";
            string name2 = "PB001-Input3.pptx";
            DirectoryInfo sourceDir = new DirectoryInfo("../../../../TestFiles/");
            FileInfo source1Pptx = new FileInfo(Path.Combine(sourceDir.FullName, name1));
            FileInfo source2Pptx = new FileInfo(Path.Combine(sourceDir.FullName, name2));

            List<SlideSource> sources = null;
            sources = new List<SlideSource>()
            {
                new SlideSource(new PmlDocument(source2Pptx.FullName), 0, true),
                new SlideSource(new PmlDocument(source1Pptx.FullName), 1, true),
            };
            var processedDestPptx = new FileInfo(Path.Combine(TestUtil.TempDir.FullName, "PB004-Formatting.pptx"));
            PresentationBuilder.BuildPresentation(sources, processedDestPptx.FullName);
        }

        [Fact]
        public void PB005_Formatting()
        {
            string name1 = "PB001-Input1.pptx";
            string name2 = "PB001-Input3.pptx";
            DirectoryInfo sourceDir = new DirectoryInfo("../../../../TestFiles/");
            FileInfo source1Pptx = new FileInfo(Path.Combine(sourceDir.FullName, name1));
            FileInfo source2Pptx = new FileInfo(Path.Combine(sourceDir.FullName, name2));

            List<SlideSource> sources = null;
            sources = new List<SlideSource>()
            {
                new SlideSource(new PmlDocument(source2Pptx.FullName), 0, 0, true),
                new SlideSource(new PmlDocument(source1Pptx.FullName), 1, true),
                new SlideSource(new PmlDocument(source2Pptx.FullName), 0, true),
            };
            var processedDestPptx = new FileInfo(Path.Combine(TestUtil.TempDir.FullName, "PB005-Formatting.pptx"));
            PresentationBuilder.BuildPresentation(sources, processedDestPptx.FullName);
        }

#if NETCOREAPP3_1_OR_GREATER
        [Fact(Skip="Bug in netcore 2.0 and later : https://github.com/OfficeDev/Open-Xml-PowerTools/pull/238#issuecomment-412375570")]
#else
        [Fact]
#endif
        public void PB006_VideoFormats()
        {
            // This presentation contains videos with content types video/mp4, video/quicktime, video/unknown, video/x-ms-asf, and video/x-msvideo.
            DirectoryInfo sourceDir = new DirectoryInfo("../../../../TestFiles/");
            FileInfo sourcePptx = new FileInfo(Path.Combine(sourceDir.FullName, "PP006-Videos.pptx"));

            var oldMediaDataContentTypes = GetMediaDataContentTypes(sourcePptx);

            List<SlideSource> sources = null;
            sources = new List<SlideSource>()
            {
                new SlideSource(new PmlDocument(sourcePptx.FullName), true),
            };
            var processedDestPptx = new FileInfo(Path.Combine(TestUtil.TempDir.FullName, "PB006-Videos.pptx"));
            PresentationBuilder.BuildPresentation(sources, processedDestPptx.FullName);

            var newMediaDataContentTypes = GetMediaDataContentTypes(processedDestPptx);

            Assert.Equal(oldMediaDataContentTypes, newMediaDataContentTypes);
        }

        [Theory]
        [InlineData("Presentation.pptx")] // pictures and SmartArt
        [InlineData("CU019-Chart-Embedded-Xlsx-41.pptx")]
        [InlineData("PB001-Input1.pptx", "PB001-Input2.pptx", "PB001-Input3.pptx", "Presentation.pptx")]
        public void PB007_KeepsImagesSmartArtAndCharts(params string[] names)
        {
            var sources = names.Select(n => new SlideSource(LoadPml(n), true)).ToList();

            var merged = PresentationBuilder.BuildPresentation(sources);

            Assert.Empty(GetBrokenReferences(merged));
            Assert.Equal(sources.SelectMany(s => DescribeSlides(s.PmlDocument)).ToList(), DescribeSlides(merged));
        }

        [Fact]
        public void PB008_MissingImageRelationshipBecomesNullRelationship()
        {
            var source = ModifyPackage(LoadPml("PB001-Input2.pptx"), package =>
            {
                var slide = package.GetParts()
                    .First(p => p.Uri.OriginalString.StartsWith("/ppt/slides/slide") && ReadXml(p).Descendants(A.blip).Any());
                var xml = ReadXml(slide);
                var blip = xml.Descendants(A.blip).First();
                blip.SetAttributeValue(R.embed, "rIdMissing");
                blip.Add(new XElement(A.extLst, new XElement(A.ext,
                    new XElement(A14.imgProps, new XElement(A14.imgLayer, new XAttribute(R.embed, "rIdMissingLayer"))))));
                using (var stream = slide.GetStream(FileMode.Create))
                    xml.Save(stream);
            });

            var merged = PresentationBuilder.BuildPresentation(
                new List<SlideSource> { new SlideSource(source, true) });

            ModifyPackage(merged, package =>
            {
                var relationships = package.GetParts()
                    .Where(p => p.Uri.OriginalString.StartsWith("/ppt/slides/slide"))
                    .SelectMany(p => p.GetRelationships())
                    .Where(r => r.Id.StartsWith("rIdMissing"))
                    .ToList();
                Assert.Equal(2, relationships.Count);
                Assert.All(relationships, r => Assert.Equal("NULL", r.TargetUri.OriginalString));
            });
        }

        [Fact]
        public void PB009_KeepsOleObjectRelationshipOfChart()
        {
            const string oleObjectType = "http://schemas.openxmlformats.org/officeDocument/2006/relationships/oleObject";
            var source = ModifyPackage(LoadPml("CU019-Chart-Embedded-Xlsx-41.pptx"), package =>
            {
                var chart = package.GetParts().Single(p => p.ContentType.EndsWith("drawingml.chart+xml"));
                var embedding = chart.GetRelationships().Single(r => r.RelationshipType.EndsWith("/package"));
                chart.DeleteRelationship(embedding.Id);
                chart.CreateRelationship(embedding.TargetUri, TargetMode.Internal, oleObjectType, embedding.Id);
            });

            var merged = PresentationBuilder.BuildPresentation(
                new List<SlideSource> { new SlideSource(source, true) });

            ModifyPackage(merged, package =>
            {
                var chart = package.GetParts().Single(p => p.ContentType.EndsWith("drawingml.chart+xml"));
                var externalDataId = (string)ReadXml(chart).Descendants(C.externalData).Single().Attribute(R.id);
                var relationship = chart.GetRelationship(externalDataId);
                Assert.Equal(oleObjectType, relationship.RelationshipType);
                Assert.True(package.PartExists(PackUriHelper.ResolvePartUri(chart.Uri, relationship.TargetUri)));
            });
        }

        private static PmlDocument LoadPml(string name)
        {
            DirectoryInfo sourceDir = new DirectoryInfo("../../../../TestFiles/");
            return new PmlDocument(Path.Combine(sourceDir.FullName, name));
        }

        private static PmlDocument ModifyPackage(PmlDocument document, Action<Package> action)
        {
            using (var stream = new MemoryStream())
            {
                stream.Write(document.DocumentByteArray, 0, document.DocumentByteArray.Length);
                using (var package = Package.Open(stream, FileMode.Open, FileAccess.ReadWrite))
                    action(package);
                return new PmlDocument("modified.pptx", stream.ToArray());
            }
        }

        private static XDocument ReadXml(PackagePart part)
        {
            using (var stream = part.GetStream(FileMode.Open, FileAccess.Read))
                return XDocument.Load(stream);
        }

        // Relationship ids used in the markup of a part which the part has no relationship for.
        private static List<string> GetBrokenReferences(PmlDocument document)
        {
            using (var stream = new MemoryStream(document.DocumentByteArray))
            using (PresentationDocument pDoc = PresentationDocument.Open(stream, false))
            {
                var broken = new List<string>();
                foreach (var part in pDoc.GetAllParts().Where(p => p.ContentType.EndsWith("xml")))
                {
                    var ids = new HashSet<string>(part.Parts.Select(p => p.RelationshipId)
                        .Concat(part.ExternalRelationships.Select(r => r.Id))
                        .Concat(part.HyperlinkRelationships.Select(r => r.Id))
                        .Concat(part.DataPartReferenceRelationships.Select(r => r.Id)));
                    broken.AddRange(part.GetXDocument()
                        .Descendants()
                        .Attributes()
                        .Where(a => a.Name.Namespace == R.r && a.Value.Length > 0 && !ids.Contains(a.Value))
                        .Select(a => $"{part.Uri}: {a.Name.LocalName}={a.Value}"));
                }

                return broken;
            }
        }

        // For every slide, the tree of parts it uses; binary parts are identified by their content.
        // Chart styles and the cached SmartArt drawing are left out: PresentationBuilder does not copy them.
        private static List<string> DescribeSlides(PmlDocument document)
        {
            using (var stream = new MemoryStream(document.DocumentByteArray))
            using (PresentationDocument pDoc = PresentationDocument.Open(stream, false))
            {
                var presentationPart = pDoc.PresentationPart;
                return presentationPart.GetXDocument()
                    .Descendants(P.sldId)
                    .Select(s => DescribeRelatedParts(presentationPart.GetPartById((string)s.Attribute(R.id))))
                    .ToList();
            }
        }

        private static string DescribeRelatedParts(OpenXmlPart part)
        {
            var descriptions = part.Parts
                .Select(p => p.OpenXmlPart)
                .Where(p => !(p is SlideLayoutPart || p is NotesSlidePart || p is SlidePart))
                .Where(p => !(p is ChartStylePart || p is ChartColorStylePart || p is DiagramPersistLayoutPart))
                .Select(p => p is ImagePart || p is EmbeddedPackagePart
                    ? $"{p.GetType().Name} {HashContent(p)}"
                    : $"{p.GetType().Name}({DescribeRelatedParts(p)})")
                .Distinct()
                .OrderBy(d => d, StringComparer.Ordinal);
            return string.Join(", ", descriptions);
        }

        private static string HashContent(OpenXmlPart part)
        {
            using (var sha = SHA256.Create())
            using (var stream = part.GetStream(FileMode.Open, FileAccess.Read))
                return Convert.ToBase64String(sha.ComputeHash(stream));
        }

        private static string[] GetMediaDataContentTypes(FileInfo fi)
        {
            using (PresentationDocument ptDoc = PresentationDocument.Open(fi.FullName, false))
            {
                return ptDoc.PresentationPart.SlideParts.SelectMany(
                        p => p.DataPartReferenceRelationships.Select(d => d.DataPart.ContentType))
                    .Distinct()
                    .OrderBy(m => m)
                    .ToArray();
            }
        }
    }
}

#endif
