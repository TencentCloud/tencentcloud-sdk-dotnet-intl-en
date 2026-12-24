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

namespace TencentCloud.Cngw.V20230418.Models
{
    using System.Collections.Generic;

    public class AIGWTokenLengthRouteRule : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>Lower bound of the token length, inclusive. 0 is valid.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MinTokenLength")]
        public long? MinTokenLength{ get; set; }

        /// <summary>
        /// <p>Upper bound of the token length, inclusive.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MaxTokenLength")]
        public long? MaxTokenLength{ get; set; }

        /// <summary>
        /// <p>Secondary route to be executed when this segment is matched.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Target")]
        public AIGWLLMModelServiceSubRoute Target{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "MinTokenLength", this.MinTokenLength);
            this.SetParamSimple(map, prefix + "MaxTokenLength", this.MaxTokenLength);
            this.SetParamObj(map, prefix + "Target.", this.Target);
        }
    }
}

