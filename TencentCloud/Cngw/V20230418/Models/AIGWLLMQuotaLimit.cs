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

    public class AIGWLLMQuotaLimit : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>Maximum number of requests per minute for this ModelService. 0 indicates no limit are imposed on this dimension.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RPMLimit")]
        public long? RPMLimit{ get; set; }

        /// <summary>
        /// <p>Maximum number of tokens per minute for this ModelService. The value 0 indicates no limit is imposed from this dimension.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TPMLimit")]
        public long? TPMLimit{ get; set; }

        /// <summary>
        /// <p>Concurrency rate limiting.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ConcurrentCountLimit")]
        public long? ConcurrentCountLimit{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "RPMLimit", this.RPMLimit);
            this.SetParamSimple(map, prefix + "TPMLimit", this.TPMLimit);
            this.SetParamSimple(map, prefix + "ConcurrentCountLimit", this.ConcurrentCountLimit);
        }
    }
}

