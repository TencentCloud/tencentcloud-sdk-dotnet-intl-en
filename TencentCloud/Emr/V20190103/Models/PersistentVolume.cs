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

    public class PersistentVolume : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>CBS storage volume.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CBSVolumes")]
        public CBSVolume[] CBSVolumes{ get; set; }

        /// <summary>
        /// <p>CFS storage volume.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CFSVolumes")]
        public CFSVolume[] CFSVolumes{ get; set; }

        /// <summary>
        /// <p>COS storage volume.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("COSVolumes")]
        public COSVolume[] COSVolumes{ get; set; }

        /// <summary>
        /// <p>Storage volume name (the YAML submission has no storage volume type).</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StorageVolumeName")]
        public string[] StorageVolumeName{ get; set; }

        /// <summary>
        /// <p>Storage volume list.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VolumeMounts")]
        public VolumeMount[] VolumeMounts{ get; set; }

        /// <summary>
        /// <p>Storage volume details.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StorageVolumeDetail")]
        public StorageVolumeDetail[] StorageVolumeDetail{ get; set; }

        /// <summary>
        /// <p>CFS Turbo storage volume.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CFSTurboVolumes")]
        public CFSTurboVolume[] CFSTurboVolumes{ get; set; }

        /// <summary>
        /// <p>GooseFS volume mount information.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("GooseFSVolumes")]
        public GooseFSVolume[] GooseFSVolumes{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamArrayObj(map, prefix + "CBSVolumes.", this.CBSVolumes);
            this.SetParamArrayObj(map, prefix + "CFSVolumes.", this.CFSVolumes);
            this.SetParamArrayObj(map, prefix + "COSVolumes.", this.COSVolumes);
            this.SetParamArraySimple(map, prefix + "StorageVolumeName.", this.StorageVolumeName);
            this.SetParamArrayObj(map, prefix + "VolumeMounts.", this.VolumeMounts);
            this.SetParamArrayObj(map, prefix + "StorageVolumeDetail.", this.StorageVolumeDetail);
            this.SetParamArrayObj(map, prefix + "CFSTurboVolumes.", this.CFSTurboVolumes);
            this.SetParamArrayObj(map, prefix + "GooseFSVolumes.", this.GooseFSVolumes);
        }
    }
}

