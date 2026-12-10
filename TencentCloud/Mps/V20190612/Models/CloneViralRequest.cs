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

namespace TencentCloud.Mps.V20190612.Models
{
    using System.Collections.Generic;

    public class CloneViralRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>Viral video Url</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VideoUrl")]
        public string VideoUrl{ get; set; }

        /// <summary>
        /// <p>Product information</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Product")]
        public CloneViralProduct Product{ get; set; }

        /// <summary>
        /// <p>AIGC video-related parameters</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AIGCParam")]
        public CloneViralAIGC AIGCParam{ get; set; }

        /// <summary>
        /// <p>Content/style-related parameters</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ContentParam")]
        public CloneViralContent ContentParam{ get; set; }

        /// <summary>
        /// <p>Model appearance</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Persona")]
        public CloneViralPersona Persona{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "VideoUrl", this.VideoUrl);
            this.SetParamObj(map, prefix + "Product.", this.Product);
            this.SetParamObj(map, prefix + "AIGCParam.", this.AIGCParam);
            this.SetParamObj(map, prefix + "ContentParam.", this.ContentParam);
            this.SetParamObj(map, prefix + "Persona.", this.Persona);
        }
    }
}

