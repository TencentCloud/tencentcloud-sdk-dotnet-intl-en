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

namespace TencentCloud.Emr.V20190103.Models
{
    using System.Collections.Generic;

    public class StopParams : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Security mode: safe.
        /// Default mode: default.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StopPolicy")]
        public string StopPolicy{ get; set; }

        /// <summary>
        /// Number of threads.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ThreadCount")]
        public long? ThreadCount{ get; set; }

        /// <summary>
        /// Graceful stop timeout period (s).
        /// </summary>
        [Newtonsoft.Json.JsonProperty("GraceDownTime")]
        public long? GraceDownTime{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "StopPolicy", this.StopPolicy);
            this.SetParamSimple(map, prefix + "ThreadCount", this.ThreadCount);
            this.SetParamSimple(map, prefix + "GraceDownTime", this.GraceDownTime);
        }
    }
}

