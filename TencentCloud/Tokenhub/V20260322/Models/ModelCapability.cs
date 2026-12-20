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

namespace TencentCloud.Tokenhub.V20260322.Models
{
    using System.Collections.Generic;

    public class ModelCapability : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>Capability flag.</p><p>Enumeration values:</p><ul><li>DeepThink: Deep thinking</li><li>StructOutput: Structured output</li><li>WebSearch: Online search</li><li>FunctionCall: Function Calling</li><li>InputText: Text input</li><li>InputImage: Image input</li><li>InputVideo: Video input</li><li>InputAudio: Audio input</li><li>Input3DModelFile: 3D model file input</li><li>InputFile: File input</li><li>OutputText: Text output</li><li>OutputImage: Image output</li><li>OutputVideo: Video output</li><li>OutputAudio: Audio output</li><li>Output3DModelFile: 3D model file output</li><li>CompletionsAPI: Completions API</li><li>AnthropicAPI: Anthropic API</li><li>ResponsesAPI: Response API</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CapabilityName")]
        public string CapabilityName{ get; set; }

        /// <summary>
        /// <p>Capacity value.</p><p>Enumeration values:</p><ul><li>true: support</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CapabilityValue")]
        public string CapabilityValue{ get; set; }

        /// <summary>
        /// <p>Capacity display name.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DisplayName")]
        public string DisplayName{ get; set; }

        /// <summary>
        /// <p>Capability description.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Description")]
        public string Description{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "CapabilityName", this.CapabilityName);
            this.SetParamSimple(map, prefix + "CapabilityValue", this.CapabilityValue);
            this.SetParamSimple(map, prefix + "DisplayName", this.DisplayName);
            this.SetParamSimple(map, prefix + "Description", this.Description);
        }
    }
}

