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

namespace TencentCloud.Adp.V20260520.Models
{
    using System.Collections.Generic;

    public class AppOperation : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Creator
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Creator")]
        public string Creator{ get; set; }

        /// <summary>
        /// Creator UIN
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreatorUin")]
        public string CreatorUin{ get; set; }

        /// <summary>
        /// Creator account (for private scenarios)
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreatorUserAccount")]
        public string CreatorUserAccount{ get; set; }

        /// <summary>
        /// Last modified (Unix timestamp in seconds).
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UpdateTime")]
        public string UpdateTime{ get; set; }

        /// <summary>
        /// Last modified by
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Updater")]
        public string Updater{ get; set; }

        /// <summary>
        /// Modifier UIN
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UpdaterUin")]
        public string UpdaterUin{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Creator", this.Creator);
            this.SetParamSimple(map, prefix + "CreatorUin", this.CreatorUin);
            this.SetParamSimple(map, prefix + "CreatorUserAccount", this.CreatorUserAccount);
            this.SetParamSimple(map, prefix + "UpdateTime", this.UpdateTime);
            this.SetParamSimple(map, prefix + "Updater", this.Updater);
            this.SetParamSimple(map, prefix + "UpdaterUin", this.UpdaterUin);
        }
    }
}

