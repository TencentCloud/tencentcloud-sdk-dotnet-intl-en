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

namespace TencentCloud.Iai.V20200303.Models
{
    using System.Collections.Generic;

    public class ResultsReturnsByGroup : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Position of detected face frame
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FaceRect")]
        public FaceRect FaceRect{ get; set; }

        /// <summary>
        /// Recognition result.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("GroupCandidates")]
        public GroupCandidate[] GroupCandidates{ get; set; }

        /// <summary>
        /// Status return code of detected face image. 0: normal. 
        /// -1601: the image quality control requirement is not met; in this case, `Candidate` is empty.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RetCode")]
        public long? RetCode{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamObj(map, prefix + "FaceRect.", this.FaceRect);
            this.SetParamArrayObj(map, prefix + "GroupCandidates.", this.GroupCandidates);
            this.SetParamSimple(map, prefix + "RetCode", this.RetCode);
        }
    }
}

