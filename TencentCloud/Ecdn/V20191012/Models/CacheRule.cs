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

namespace TencentCloud.Ecdn.V20191012.Models
{
    using System.Collections.Generic;

    public class CacheRule : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Cache type. Valid values: all (all files), file (extension type), directory (directory), path (full path), index (homepage).
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CacheType")]
        public string CacheType{ get; set; }

        /// <summary>
        /// Cached content list.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CacheContents")]
        public string[] CacheContents{ get; set; }

        /// <summary>
        /// Cache time in seconds.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CacheTime")]
        public long? CacheTime{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "CacheType", this.CacheType);
            this.SetParamArraySimple(map, prefix + "CacheContents.", this.CacheContents);
            this.SetParamSimple(map, prefix + "CacheTime", this.CacheTime);
        }
    }
}

