/*
 * Copyright (c) 2018-2025 Tencent. All Rights Reserved.
 *
 * Licensed under the Apache License, Version 2.0 (the "License");
 * you may not use this file except in compliance with the License.
 * You may obtain a copy of the License at
 *
 *     http://www.apache.org/licenses/LICENSE-2.0
 *
 * Unless required by applicable law or agreed to in writing,
 * software distributed under the License is distributed on an
 * "AS IS" BASIS, WITHOUT WARRANTIES OR CONDITIONS OF ANY
 * KIND, either express or implied.  See the License for the
 * specific language governing permissions and limitations
 * under the License.
 */

namespace TencentCloud.Vod.V20180717.Models
{
    using System.Collections.Generic;

    public class MPSAIAnalysisTemplateForUpdate : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>Unique identifier of the video content analysis template.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Definition")]
        public long? Definition{ get; set; }

        /// <summary>
        /// <p>Video analysis template name. Length limit: 64 characters.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Name")]
        public string Name{ get; set; }

        /// <summary>
        /// <p>Video analysis template description. Length limit: 256 characters.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Comment")]
        public string Comment{ get; set; }

        /// <summary>
        /// <p>Intelligent Classification Task Control Parameters.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ClassificationConfigure")]
        public MPSAIAnalysisConfigureInfo ClassificationConfigure{ get; set; }

        /// <summary>
        /// <p>Control parameters for the intelligent tag task.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TagConfigure")]
        public MPSAIAnalysisConfigureInfo TagConfigure{ get; set; }

        /// <summary>
        /// <p>Intelligent Cover Task Control Parameters.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CoverConfigure")]
        public MPSAIAnalysisConfigureInfo CoverConfigure{ get; set; }

        /// <summary>
        /// <p>Control parameters for the intelligent frame tagging task.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FrameTagConfigure")]
        public MPSAIAnalysisConfigureInfo FrameTagConfigure{ get; set; }

        /// <summary>
        /// <p>Intelligent splitting task control parameter.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SplitConfigure")]
        public MPSAIAnalysisConfigureInfo SplitConfigure{ get; set; }

        /// <summary>
        /// <p>Control parameters for the intelligent highlights task.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HighlightConfigure")]
        public MPSAIAnalysisConfigureInfo HighlightConfigure{ get; set; }

        /// <summary>
        /// <p>Control parameters for the intelligent opening and ending sequences task.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OpeningAndEndingConfigure")]
        public MPSAIAnalysisConfigureInfo OpeningAndEndingConfigure{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Definition", this.Definition);
            this.SetParamSimple(map, prefix + "Name", this.Name);
            this.SetParamSimple(map, prefix + "Comment", this.Comment);
            this.SetParamObj(map, prefix + "ClassificationConfigure.", this.ClassificationConfigure);
            this.SetParamObj(map, prefix + "TagConfigure.", this.TagConfigure);
            this.SetParamObj(map, prefix + "CoverConfigure.", this.CoverConfigure);
            this.SetParamObj(map, prefix + "FrameTagConfigure.", this.FrameTagConfigure);
            this.SetParamObj(map, prefix + "SplitConfigure.", this.SplitConfigure);
            this.SetParamObj(map, prefix + "HighlightConfigure.", this.HighlightConfigure);
            this.SetParamObj(map, prefix + "OpeningAndEndingConfigure.", this.OpeningAndEndingConfigure);
        }
    }
}

