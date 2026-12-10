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

namespace TencentCloud.Teo.V20220901.Models
{
    using System.Collections.Generic;

    public class CacheConfigParameters : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Cache configuration follows the origin site. At most one of FollowOrigin, NoCache, and CustomTime can be configured with Switch on.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FollowOrigin")]
        public FollowOrigin FollowOrigin{ get; set; }

        /// <summary>
        /// No cache configuration. For FollowOrigin, NoCache, and CustomTime, at most one Switch can be set to on.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NoCache")]
        public NoCache NoCache{ get; set; }

        /// <summary>
        /// Custom cache time configuration. For FollowOrigin, NoCache, and CustomTime, at most one can have Switch set to on.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CustomTime")]
        public CacheConfigCustomTime CustomTime{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamObj(map, prefix + "FollowOrigin.", this.FollowOrigin);
            this.SetParamObj(map, prefix + "NoCache.", this.NoCache);
            this.SetParamObj(map, prefix + "CustomTime.", this.CustomTime);
        }
    }
}

