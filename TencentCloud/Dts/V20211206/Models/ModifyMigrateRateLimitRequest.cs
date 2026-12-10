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

namespace TencentCloud.Dts.V20211206.Models
{
    using System.Collections.Generic;

    public class ModifyMigrateRateLimitRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Migration task ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("JobId")]
        public string JobId{ get; set; }

        /// <summary>
        /// Number of full export threads for migration task. Value range: 1-16.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DumpThread")]
        public long? DumpThread{ get; set; }

        /// <summary>
        /// The full export Rps for migration task. The value needs to be greater than 0.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DumpRps")]
        public long? DumpRps{ get; set; }

        /// <summary>
        /// Number of full import threads for migration task. Value range: 1-16.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LoadThread")]
        public long? LoadThread{ get; set; }

        /// <summary>
        /// Number of incremental import threads for migration task. Value range: 1-128.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SinkerThread")]
        public long? SinkerThread{ get; set; }

        /// <summary>
        /// Limits for full import Rps.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LoadRps")]
        public long? LoadRps{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "JobId", this.JobId);
            this.SetParamSimple(map, prefix + "DumpThread", this.DumpThread);
            this.SetParamSimple(map, prefix + "DumpRps", this.DumpRps);
            this.SetParamSimple(map, prefix + "LoadThread", this.LoadThread);
            this.SetParamSimple(map, prefix + "SinkerThread", this.SinkerThread);
            this.SetParamSimple(map, prefix + "LoadRps", this.LoadRps);
        }
    }
}

