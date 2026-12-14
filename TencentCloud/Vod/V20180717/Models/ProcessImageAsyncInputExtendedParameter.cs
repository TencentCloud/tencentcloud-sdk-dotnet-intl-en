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

    public class ProcessImageAsyncInputExtendedParameter : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>Prompt for the input model.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Prompts")]
        public string[] Prompts{ get; set; }

        /// <summary>
        /// <p>Erase mask. White areas are erased, and black areas are retained.<br>Valid only in the general object and person erasure template.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MaskInfo")]
        public ImageMaskInfo MaskInfo{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamArraySimple(map, prefix + "Prompts.", this.Prompts);
            this.SetParamObj(map, prefix + "MaskInfo.", this.MaskInfo);
        }
    }
}

