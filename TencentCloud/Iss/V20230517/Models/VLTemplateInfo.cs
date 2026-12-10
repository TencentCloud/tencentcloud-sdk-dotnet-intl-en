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

namespace TencentCloud.Iss.V20230517.Models
{
    using System.Collections.Generic;

    public class VLTemplateInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>Template ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VLTemplateId")]
        public string VLTemplateId{ get; set; }

        /// <summary>
        /// <p>AI model</p><p>Enumeration values:</p><ul><li>IVC-G: Default large model for view</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AIModel")]
        public string AIModel{ get; set; }

        /// <summary>
        /// <p>AI scenario name</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Name")]
        public string Name{ get; set; }

        /// <summary>
        /// <p>AI scenario description</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Describe")]
        public string Describe{ get; set; }

        /// <summary>
        /// <p>Prompt content</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Prompt")]
        public string Prompt{ get; set; }

        /// <summary>
        /// <p>Analysis mode</p><p>Enumeration values:</p><ul><li>image: Image mode</li><li>video: Video mode</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AnalysisMode")]
        public string AnalysisMode{ get; set; }

        /// <summary>
        /// <p>Image scenario configuration</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ImageConfig")]
        public ImageSceneInfo ImageConfig{ get; set; }

        /// <summary>
        /// <p>Effective period list</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Times")]
        public EffectiveTime[] Times{ get; set; }

        /// <summary>
        /// <p>Creation time.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreatedAt")]
        public string CreatedAt{ get; set; }

        /// <summary>
        /// <p>Last update time</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UpdatedAt")]
        public string UpdatedAt{ get; set; }

        /// <summary>
        /// <p>Whether associated with a visual understanding plan</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsUsed")]
        public bool? IsUsed{ get; set; }

        /// <summary>
        /// <p>Video scene configuration</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VideoConfig")]
        public VideoSceneInfo VideoConfig{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "VLTemplateId", this.VLTemplateId);
            this.SetParamSimple(map, prefix + "AIModel", this.AIModel);
            this.SetParamSimple(map, prefix + "Name", this.Name);
            this.SetParamSimple(map, prefix + "Describe", this.Describe);
            this.SetParamSimple(map, prefix + "Prompt", this.Prompt);
            this.SetParamSimple(map, prefix + "AnalysisMode", this.AnalysisMode);
            this.SetParamObj(map, prefix + "ImageConfig.", this.ImageConfig);
            this.SetParamArrayObj(map, prefix + "Times.", this.Times);
            this.SetParamSimple(map, prefix + "CreatedAt", this.CreatedAt);
            this.SetParamSimple(map, prefix + "UpdatedAt", this.UpdatedAt);
            this.SetParamSimple(map, prefix + "IsUsed", this.IsUsed);
            this.SetParamObj(map, prefix + "VideoConfig.", this.VideoConfig);
        }
    }
}

